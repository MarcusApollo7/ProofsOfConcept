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
    public IReadOnlyDictionary<string, Settlement> SettlementsByNodeId => _settlements;

    private readonly Dictionary<string, Settlement> _settlements = new(StringComparer.OrdinalIgnoreCase);

    public EconomicWorld(EconomicMap map)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
        foreach(EconomicMap.EconNode node in Map.Nodes)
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

            settlement.Stockpile.Clear();
            settlement.TargetStock.Clear();
            LoadGoods(settlementData.Stockpile, settlement.Stockpile, tradeGoods, fileName, settlementData.NodeId);
            LoadGoods(settlementData.TargetStock, settlement.TargetStock, tradeGoods, fileName, settlementData.NodeId);
        }
    }

    private static void LoadGoods(
        Dictionary<string, decimal> source,
        Dictionary<TradeGood, decimal> destination,
        TradeGoodCatalog tradeGoods,
        string fileName,
        string nodeId)
    {
        if (source == null)
            return;

        foreach ((string goodName, decimal quantity) in source)
        {
            if (quantity < 0 || !Enum.TryParse(goodName, true, out GoodTypeEnum goodType) || !Enum.IsDefined(goodType))
                throw new InvalidDataException($"Settlement '{nodeId}' in '{fileName}' has invalid good or quantity '{goodName}'.");

            try
            {
                destination.Add(tradeGoods.Get(goodType), quantity);
            }
            catch (KeyNotFoundException exception)
            {
                throw new InvalidDataException($"Settlement '{nodeId}' in '{fileName}' references uncatalogued good '{goodName}'.", exception);
            }
        }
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

            TradeAlongRoute(seller, buyer, connection.Cost);
            if (connection.Bidirectional)
                TradeAlongRoute(buyer, seller, connection.Cost);
        }

        EconTurnNum++;
    }

    private static void TradeAlongRoute(Settlement seller, Settlement buyer, float routeCost)
    {
        foreach (TradeOrder order in seller.SellSurplus())
        {
            if (!buyer.DemandGoods().Any(demand => demand.Good == order.Good) ||
                !buyer.BuyConditions(seller.GetLocalPrice(order.Good), (decimal)routeCost))
            {
                continue;
            }

            seller.TransferSurplusTo(buyer, order.Good);
        }
    }
}
