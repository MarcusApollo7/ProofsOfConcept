using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using POCLibrary.Economics.EconMap;
using POCLibrary.Economics.Market;
using POCLibrary.Economics.Merchant;

namespace POCLibrary.Economics;

public class EconManager
{
    public EconomicMap EcoMap;
    public MarketManager MarketManager;
    public void LoadContent()
    {
        using var streamEN = TitleContainer.OpenStream(
            "Content/CustomContent/Economics/EconNodes.json");

        EconNodesFile dataEN = JsonSerializer.Deserialize<EconNodesFile>(
            streamEN,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("EconNodes.json was empty or invalid.");

        List<Settlement> nodes = [];
        foreach (EconNodeData node in dataEN.Nodes)
        {
            nodes.Add(new Settlement(
                node.Name, node.Faction, node.X, node.Y, node.Z, node.Treasury, node.Population));
        }
        EcoMap = new(nodes);
        streamEN.Close();


        using var streamTG = TitleContainer.OpenStream(
        "Content/CustomContent/Economics/TradeGoods.json");

        List<TradeGoodData> dataTG = JsonSerializer.Deserialize<List<TradeGoodData>>(
            streamTG,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("TradeGoods.json was empty or invalid.");
        List<TradeGood> tradeGoods = [];
        foreach (TradeGoodData tradeGood in dataTG)
        {
            tradeGoods.Add(new TradeGood(
                tradeGood.GoodType, tradeGood.BasePrice, tradeGood.CargoCost));
        }
        MarketManager = new(nodes, tradeGoods);
        streamTG.Close();
    }
    public void Update(GameTime gameTime)
    {
        MarketManager.Update();
    }
    public override string ToString()
    {
        return EcoMap.ToString() + MarketManager.ToString();
    }
    
    public static Dictionary<TradeGood, decimal> AddDictionaries(Dictionary<TradeGood, decimal> A, Dictionary<TradeGood, decimal> B)
    {
        foreach(var (good, qty) in A)
        {
            foreach(var (good2, qty2) in B)
            {
                if (good == good2)
                    A[good] = qty + qty2;
                else
                    A[good2] = qty2;
            }
        }
        return A;
    }
}
public sealed class EconNodesFile
{
    public List<EconNodeData> Nodes { get; set; } = [];
}
public sealed class EconNodeData
{
    public string Name { get; set; } = "";
    public decimal X { get; set; }
    public decimal Y { get; set; }
    public decimal Z { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FactionEnum Faction {get; set; }
    public decimal Treasury {get; set; }
    public int Population {get; set; }
}
public sealed class TradeGoodData
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GoodTypeEnum GoodType {get; set; }
    public decimal BasePrice {get; set; }
    public decimal CargoCost {get; set; }
}