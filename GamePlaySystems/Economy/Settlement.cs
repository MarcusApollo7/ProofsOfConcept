using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public sealed class Settlement
{
    private readonly Dictionary<TradeGood, decimal> _stockpile = [];
    private readonly Dictionary<TradeGood, decimal> _targetStock = [];
    private readonly Dictionary<TradeGood, decimal> _demandedGoods = [];
    private readonly Dictionary<TradeGood, decimal> _suppliedGoods = [];
    private readonly Dictionary<TradeGood, decimal> _boughtGoods = [];
    private readonly List<Building> _buildings = [];

    public string NodeId { get; }
    public FactionEnum Faction { get; set; }
    public decimal BuyingPower { get; set; }
    public decimal Treasury { get; private set; }
    public IReadOnlyList<Building> Buildings { get; }
    public IReadOnlyDictionary<TradeGood, decimal> Stockpile { get; }
    public IReadOnlyDictionary<TradeGood, decimal> TargetStock { get; }
    public IReadOnlyDictionary<TradeGood, decimal> DemandedGoods { get; }
    public IReadOnlyDictionary<TradeGood, decimal> SuppliedGoods { get; }
    public IReadOnlyDictionary<TradeGood, decimal> BoughtGoods { get; }

    public Settlement(string nodeId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
        NodeId = nodeId;
        Buildings = _buildings.AsReadOnly();
        Stockpile = new ReadOnlyDictionary<TradeGood, decimal>(_stockpile);
        TargetStock = new ReadOnlyDictionary<TradeGood, decimal>(_targetStock);
        DemandedGoods = new ReadOnlyDictionary<TradeGood, decimal>(_demandedGoods);
        SuppliedGoods = new ReadOnlyDictionary<TradeGood, decimal>(_suppliedGoods);
        BoughtGoods = new ReadOnlyDictionary<TradeGood, decimal>(_boughtGoods);
    }

    public void AddBuilding(Building building)
    {
        ArgumentNullException.ThrowIfNull(building);
        _buildings.Add(building);
    }

    public void SetStockpile(TradeGood good, decimal quantity)
    {
        SetQuantity(_stockpile, good, quantity, nameof(quantity));
    }

    public void SetTargetStock(TradeGood good, decimal quantity)
    {
        SetQuantity(_targetStock, good, quantity, nameof(quantity));
    }

    internal void LoadStockpile(
        IReadOnlyDictionary<TradeGood, decimal> stockpile,
        IReadOnlyDictionary<TradeGood, decimal> targetStock)
    {
        ArgumentNullException.ThrowIfNull(stockpile);
        ArgumentNullException.ThrowIfNull(targetStock);
        ValidateQuantities(stockpile, nameof(stockpile));
        ValidateQuantities(targetStock, nameof(targetStock));

        _stockpile.Clear();
        _targetStock.Clear();
        CopyQuantities(stockpile, _stockpile);
        CopyQuantities(targetStock, _targetStock);
    }

    private static void SetQuantity(
        Dictionary<TradeGood, decimal> quantities,
        TradeGood good,
        decimal quantity,
        string parameterName)
    {
        ArgumentNullException.ThrowIfNull(good);
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(parameterName, "Settlement quantities cannot be negative.");

        quantities[good] = quantity;
    }

    private static void ValidateQuantities(
        IReadOnlyDictionary<TradeGood, decimal> source,
        string parameterName)
    {
        foreach ((TradeGood good, decimal quantity) in source)
        {
            ArgumentNullException.ThrowIfNull(good, parameterName);
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(parameterName, "Settlement quantities cannot be negative.");
        }
    }

    private static void CopyQuantities(
        IReadOnlyDictionary<TradeGood, decimal> source,
        Dictionary<TradeGood, decimal> destination)
    {
        foreach ((TradeGood good, decimal quantity) in source)
            destination.Add(good, quantity);
    }
    public void Update()
    {
        foreach (Building building in _buildings)
        {
            ConsumeGoods(building.InputQtys);
            AddGoods(building.OutputQtys);
        }

        _demandedGoods.Clear();
        _suppliedGoods.Clear();
        HashSet<TradeGood> goods = new(_stockpile.Keys);
        goods.UnionWith(_targetStock.Keys);
        foreach (TradeGood good in goods)
        {
            decimal quantity = _stockpile.GetValueOrDefault(good, 0);
            decimal target = _targetStock.GetValueOrDefault(good, 0);
            if (quantity < target)
                _demandedGoods[good] = target - quantity;
            else if (quantity > target)
                _suppliedGoods[good] = quantity - target;
        }
    }

    internal decimal TransferSurplusTo(Settlement buyer, TradeGood good)
    {
        ArgumentNullException.ThrowIfNull(buyer);
        ArgumentNullException.ThrowIfNull(good);

        decimal quantity = Math.Min(
            _suppliedGoods.GetValueOrDefault(good, 0),
            buyer._demandedGoods.GetValueOrDefault(good, 0));
        if (quantity <= 0)
            return 0;

        _stockpile[good] -= quantity;
        buyer._stockpile[good] = buyer._stockpile.GetValueOrDefault(good, 0) + quantity;
        ReduceOrder(_suppliedGoods, good, quantity);
        ReduceOrder(buyer._demandedGoods, good, quantity);
        buyer._boughtGoods[good] = buyer._boughtGoods.GetValueOrDefault(good, 0) + quantity;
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
        return CreateTradeOrders(_suppliedGoods);
    }
    public IReadOnlyList<TradeOrder> DemandGoods()
    {
        return CreateTradeOrders(_demandedGoods);
    }
    private IReadOnlyList<TradeOrder> CreateTradeOrders(IReadOnlyDictionary<TradeGood, decimal> goods)
    {
        List<TradeOrder> orders = new(goods.Count);
        foreach (var (good, quantity) in goods)
            orders.Add(new TradeOrder(NodeId, good, quantity));

        return orders;
    }
    public bool HasDemandFor(TradeGood good)
    {
        ArgumentNullException.ThrowIfNull(good);
        return _demandedGoods.ContainsKey(good);
    }

    public decimal GetLocalPrice(TradeGood good)
    {
        ArgumentNullException.ThrowIfNull(good);

        decimal current = _stockpile.GetValueOrDefault(good, 0);
        decimal target = Math.Max(1, _targetStock.GetValueOrDefault(good, 10));

        decimal ratio = target / Math.Max(1, current);
        decimal multiplier = Math.Clamp(ratio, 0.35M, 3.5M);

        return good.BasePrice * multiplier;
    }
    private void ConsumeGoods(IReadOnlyDictionary<TradeGood, decimal> items)
    {
        foreach (var (good, qty) in items)
        {
            _stockpile[good] = Math.Max(0, _stockpile.GetValueOrDefault(good, 0) - qty);
        }
    }
    private void AddGoods(IReadOnlyDictionary<TradeGood, decimal> items)
    {
        foreach (var (good, qty) in items)
        {
            _stockpile[good] = Math.Max(0, _stockpile.GetValueOrDefault(good, 0) + qty);
        }
    }
}

public sealed record TradeOrder(string NodeId, TradeGood Good, decimal Quantity);
