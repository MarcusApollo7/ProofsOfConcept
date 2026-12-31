using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public class EconomicWorld
{
    public int EconTurnNum { get; private set; }
    public EconomicMap Map { get; }
    public EconomicTradeService TradeService { get; }
    public IReadOnlyDictionary<string, Settlement> SettlementsByNodeId => _settlements;

    private readonly Dictionary<string, Settlement> _settlements = new(StringComparer.OrdinalIgnoreCase);

    public EconomicWorld(EconomicMap map)
        : this(map, new EconomicTradeService())
    {
    }

    public EconomicWorld(EconomicMap map, EconomicTradeService tradeService)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
        TradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
        foreach (EconomicMap.EconNode node in Map.Nodes)
        {
            AddSettlement(new(node.Id));
        }
    }

    public void AddSettlement(Settlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);

        if (!Map.Nodes.Any(node =>
            string.Equals(node.Id, settlement.NodeId, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException($"Unknown map node '{settlement.NodeId}'.", nameof(settlement));
        }

        _settlements.Add(settlement.NodeId, settlement);
    }

    public bool TryGetSettlement(string nodeId, out Settlement settlement) =>
        _settlements.TryGetValue(nodeId, out settlement);

    public void LoadContent(ContentManager content, TradeGoodCatalog tradeGoods, string fileName = "Settlements.json")
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(tradeGoods);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string filePath = Path.Combine(content.RootDirectory, "Data", fileName);
        using Stream stream = TitleContainer.OpenStream(filePath);
        SettlementDataFile data = JsonSerializer.Deserialize<SettlementDataFile>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidDataException($"Settlement data file '{fileName}' is empty or invalid.");

        if (data.Settlements == null)
            throw new InvalidDataException($"Settlement data file '{fileName}' must contain a Settlements array.");

        HashSet<string> loadedNodeIds = new(StringComparer.OrdinalIgnoreCase);
        foreach (SettlementData settlementData in data.Settlements)
        {
            if (settlementData == null || string.IsNullOrWhiteSpace(settlementData.NodeId))
                throw new InvalidDataException($"Settlement data file '{fileName}' contains a settlement with no node ID.");
            if (!loadedNodeIds.Add(settlementData.NodeId))
                throw new InvalidDataException($"Settlement data file '{fileName}' contains duplicate node ID '{settlementData.NodeId}'.");
            if (!TryGetSettlement(settlementData.NodeId, out Settlement settlement))
                throw new InvalidDataException($"Settlement data file '{fileName}' references unknown map node '{settlementData.NodeId}'.");

            Dictionary<TradeGood, decimal> stockpile = LoadGoods(
                settlementData.Stockpile,
                tradeGoods,
                fileName,
                settlementData.NodeId);
            Dictionary<TradeGood, decimal> targetStock = LoadGoods(
                settlementData.TargetStock,
                tradeGoods,
                fileName,
                settlementData.NodeId);
            settlement.LoadStockpile(stockpile, targetStock);
        }
    }

    private static Dictionary<TradeGood, decimal> LoadGoods(
        Dictionary<string, decimal> source,
        TradeGoodCatalog tradeGoods,
        string fileName,
        string nodeId)
    {
        Dictionary<TradeGood, decimal> goods = [];
        if (source == null)
            return goods;

        foreach ((string goodName, decimal quantity) in source)
        {
            if (quantity < 0 || !Enum.TryParse(goodName, true, out GoodTypeEnum goodType) || !Enum.IsDefined(goodType))
                throw new InvalidDataException($"Settlement '{nodeId}' in '{fileName}' has invalid good or quantity '{goodName}'.");

            try
            {
                goods.Add(tradeGoods.Get(goodType), quantity);
            }
            catch (KeyNotFoundException exception)
            {
                throw new InvalidDataException($"Settlement '{nodeId}' in '{fileName}' references uncatalogued good '{goodName}'.", exception);
            }
        }

        return goods;
    }

    private sealed class SettlementDataFile
    {
        public SettlementData[] Settlements { get; set; }
    }

    private sealed class SettlementData
    {
        public string NodeId { get; set; }
        public Dictionary<string, decimal> Stockpile { get; set; }
        public Dictionary<string, decimal> TargetStock { get; set; }
    }

    internal void Tick()
    {
        foreach (Settlement settlement in _settlements.Values)
            settlement.Update();

        foreach (EconomicMap.EconConnection connection in Map.Connections)
        {
            if (!TryGetSettlement(connection.FromId, out Settlement seller) ||
                !TryGetSettlement(connection.ToId, out Settlement buyer))
            {
                continue;
            }

            TradeService.TradeAlongRoute(seller, buyer, (decimal)connection.Cost);
            if (connection.Bidirectional)
                TradeService.TradeAlongRoute(buyer, seller, (decimal)connection.Cost);
        }

        EconTurnNum++;
    }
}
