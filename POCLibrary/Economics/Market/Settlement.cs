using System;
using System.Collections.Generic;
using POCLibrary.Economics.EconMap;

namespace POCLibrary.Economics.Market;

public class Settlement(string name, FactionEnum faction, decimal x, decimal y, decimal z, int pop)
{
    public readonly string Name = name;
    public FactionEnum Faction {get; set; } = faction;
    public decimal BuyingPower = (decimal)(pop * 0.1);
    public readonly List<Building> Buildings;
    public MarketLocation Location {get; set; } = new(x, y, z);
    public int Population = pop;
    public decimal Treasury {get; set; } = 1000;
    public Dictionary<GoodType, decimal> Stockpile {get; } = [];
    public Dictionary<GoodType, decimal> TargetStock {get; } = [];
    public Dictionary<GoodType, decimal> DailyConsumption {get; } = [];
    public Dictionary<GoodType, decimal> DemandedGoods {get; } = [];
    public Dictionary<GoodType, decimal> SuppliedGoods {get; } = [];
    public void Update()
    {
        foreach (Building building in Buildings)
        {
            ConsumeGoods(building.Inputs);
            AddGoods(building.Outputs);
        }
        ConsumeGoods(DailyConsumption);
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
    public SellOrder SellSurplus()
    {
        return new(SuppliedGoods, Location);
    }
    public decimal GetMarketPrice(GoodType good, decimal BasePrice)
    {
        decimal current = Stockpile.GetValueOrDefault(good, 0);
        decimal target = Math.Max(1, TargetStock.GetValueOrDefault(good, 10));
        
        decimal ratio = (decimal)target / Math.Max(1, current);
        decimal multipler = Math.Clamp(ratio, 0.35M, 3.5M);

        decimal MarketPrice = BasePrice * multipler;
        return MarketPrice;
    }
    public bool BuyConditions(decimal marketPrice, decimal distanceCost)
    {
        decimal purchasePrice = marketPrice * distanceCost;
        return distanceCost <= 1.5M;
    }
    private void ConsumeGoods(Dictionary<GoodType, decimal> items)
    {
        foreach(var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) - qty);
        }
    }
    private void AddGoods(Dictionary<GoodType, decimal> items)
    {
        foreach(var (good, qty) in items)
        {
            Stockpile[good] = Math.Max(0, Stockpile.GetValueOrDefault(good, 0) + qty);
        }
    }
}



public readonly struct SellOrder(Dictionary<GoodType, decimal> GoodsSupplied, MarketLocation location)
{
    public Dictionary<GoodType, decimal> SupplyDict {get; } = GoodsSupplied;
    public MarketLocation Location {get; } = location;
}