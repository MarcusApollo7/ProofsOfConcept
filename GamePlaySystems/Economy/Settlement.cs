using System;
using System.Collections.Generic;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public class Settlement
{
    public string NodeId { get; }
    public FactionEnum Faction {get; set; }
    public decimal BuyingPower;
    public readonly List<Building> Buildings = [];
    public decimal Treasury {get; private set; }
    public Dictionary<TradeGood, decimal> Stockpile {get; } = [];
    public Dictionary<TradeGood, decimal> TargetStock {get; } = [];
    public Dictionary<TradeGood, decimal> DemandedGoods {get; } = [];
    public Dictionary<TradeGood, decimal> SuppliedGoods {get; } = [];
    public Dictionary<TradeGood, decimal> BoughtGoods {get; } = [];
    public Settlement(string nodeId, FactionEnum faction, decimal treasury, int pop)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
        NodeId = nodeId;
        Faction = faction;
        Treasury = treasury;
        BuyingPower = pop * .1M;
    }
    public void Update()
    {
        foreach (Building building in Buildings)
        {
            ConsumeGoods(building.InputQtys);
            AddGoods(building.OutputQtys);
        }
        
        foreach(var (good, qty) in Stockpile)
        {
            if (Stockpile[good] < TargetStock[good])
            {
                DemandedGoods[good] = TargetStock[good] - Stockpile[good];  
            }
            else if (Stockpile[good] > TargetStock[good])
            {
                SuppliedGoods[good] = Stockpile[good] - TargetStock[good];
            }
            else
            {
                continue;
            }
        }
    }
    public IReadOnlyList<TradeOrder> SellSurplus()
    {
        return CreateTradeOrders(SuppliedGoods);
    }
    public IReadOnlyList<TradeOrder> DemandGoods()
    {
        return CreateTradeOrders(DemandedGoods);
    }
    private IReadOnlyList<TradeOrder> CreateTradeOrders(IReadOnlyDictionary<TradeGood, decimal> goods)
    {
        List<TradeOrder> orders = new(goods.Count);
        foreach (var (good, quantity) in goods)
            orders.Add(new TradeOrder(NodeId, good, quantity));

        return orders;
    }
    public decimal GetLocalPrice(TradeGood good)
    {
        decimal current = Stockpile.GetValueOrDefault(good, 0);
        decimal target = Math.Max(1, TargetStock.GetValueOrDefault(good, 10));
        
        decimal ratio = target / Math.Max(1, current);
        decimal multipler = Math.Clamp(ratio, 0.35M, 3.5M);

        decimal MarketPrice = good.BasePrice * multipler;
        return MarketPrice;
    }
    public bool BuyConditions(decimal localMarketPrice, decimal distanceCost)
    {
        decimal purchasePrice = localMarketPrice * (1 + distanceCost);
        return distanceCost <= 1.5M;
    }
    private void ConsumeGoods(IReadOnlyDictionary<TradeGood, decimal> items)
    {
        foreach (var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) - qty);
        }
    }
    private void AddGoods(IReadOnlyDictionary<TradeGood, decimal> items)
    {
        foreach (var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) + qty);
        }
    }
}

public sealed record TradeOrder(string NodeId, TradeGood Good, decimal Quantity);
