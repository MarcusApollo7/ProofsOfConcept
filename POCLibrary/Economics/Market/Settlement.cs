using System;
using System.Collections.Generic;
using POCLibrary.Economics.EconMap;
using POCLibrary.Economics.Population;

namespace POCLibrary.Economics.Market;

public class Settlement : EconNode
{
    public FactionEnum Faction {get; set; }
    public decimal BuyingPower;
    public readonly List<Building> Buildings = [];
    private readonly PopulationObj Populations;
    public decimal Treasury {get; private set; }
    public Dictionary<TradeGood, decimal> Stockpile {get; } = [];
    public Dictionary<TradeGood, decimal> TargetStock {get; } = [];
    public Dictionary<TradeGood, decimal> DemandedGoods {get; } = [];
    public Dictionary<TradeGood, decimal> SuppliedGoods {get; } = [];
    public Dictionary<TradeGood, decimal> BoughtGoods {get; } = [];
    public Settlement(string name, FactionEnum faction, decimal x, decimal y, decimal z, decimal treasury, int pop): base(name, x, y, z)
    {   
        Faction = faction;
        Treasury = treasury;
        BuyingPower = pop * .1M;
        Populations = new(pop); 
    }
    public void Update()
    {
        foreach (Building building in Buildings)
        {
            ConsumeGoods(building.InputQtys);
            AddGoods(building.OutputQtys);
        }
        ConsumeGoods(Populations.ConsumeGoods(Stockpile));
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
    public Order SellSurplus()
    {
        return new(true, SuppliedGoods, this);
    }
    public Order DemandGoods()
    {
        return new(false, DemandedGoods, this);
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
    private void ConsumeGoods(Dictionary<TradeGood, decimal> items)
    {
        foreach(var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) - qty);
        }
    }
    private void AddGoods(Dictionary<TradeGood, decimal> items)
    {
        foreach(var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) + qty);
        }
    } 
}

public readonly struct Order(bool selling, Dictionary<TradeGood, decimal> GoodsSupplied, EconNode location)
{
    public readonly bool Selling = selling;
    public Dictionary<TradeGood, decimal> SupplyDict {get; } = GoodsSupplied;
    public EconNode Location {get; } = location;
}
