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
    public Settlement(string nodeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
        NodeId = nodeId;
    }
    public void Update()
    {
        foreach (Building building in Buildings)
        {
            ConsumeGoods(building.InputQtys);
            AddGoods(building.OutputQtys);
        }

        DemandedGoods.Clear();
        SuppliedGoods.Clear();
        HashSet<TradeGood> goods = new(Stockpile.Keys);
        goods.UnionWith(TargetStock.Keys);
        foreach (TradeGood good in goods)
        {
            decimal quantity = Stockpile.GetValueOrDefault(good, 0);
            decimal target = TargetStock.GetValueOrDefault(good, 0);
            if (quantity < target)
                DemandedGoods[good] = target - quantity;
            else if (quantity > target)
                SuppliedGoods[good] = quantity - target;
        }
    }

    internal decimal TransferSurplusTo(Settlement buyer, TradeGood good)
    {
        ArgumentNullException.ThrowIfNull(buyer);
        ArgumentNullException.ThrowIfNull(good);

        decimal quantity = Math.Min(
            SuppliedGoods.GetValueOrDefault(good, 0),
            buyer.DemandedGoods.GetValueOrDefault(good, 0));
        if (quantity <= 0)
            return 0;

        Stockpile[good] -= quantity;
        buyer.Stockpile[good] = buyer.Stockpile.GetValueOrDefault(good, 0) + quantity;
        ReduceOrder(SuppliedGoods, good, quantity);
        ReduceOrder(buyer.DemandedGoods, good, quantity);
        buyer.BoughtGoods[good] = buyer.BoughtGoods.GetValueOrDefault(good, 0) + quantity;
        return quantity;
    }

    private static void ReduceOrder(Dictionary<TradeGood, decimal> orders, TradeGood good, decimal quantity)
    {
        decimal remaining = orders[good] - quantity;
        if (remaining > 0)
            orders[good] = remaining;
        else
            orders.Remove(good);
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
