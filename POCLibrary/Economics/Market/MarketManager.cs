using System;
using System.Collections.Generic;

namespace POCLibrary.Economics.Market;

public class MarketManager
{
    public int GameDay;
    private readonly Dictionary<GoodType, decimal> GoodsBasePrices =
    new()
    {
        {GoodType.Grain, BasePrice.Grain},
        {GoodType.Meat, BasePrice.Meat},
        {GoodType.Voidcatch, BasePrice.Voidcatch},
        {GoodType.Ration, BasePrice.Ration},
        {GoodType.Wine, BasePrice.Wine},
        {GoodType.Beer, BasePrice.Beer},
        {GoodType.Liquor, BasePrice.Liquor},
        {GoodType.MoraleRations, BasePrice.MoraleRations},
        {GoodType.Tools, BasePrice.Tools}
    };
    public List<Settlement> Settlements {get; } = [];
    public List<SellOrder> GoodsSold {get; } = [];
    public MarketManager()
    {
        Settlements.Add(new("Settle_1", FactionEnum.Voider, 0, 0, 0, 10));
        Settlements.Add(new("Settle_2", FactionEnum.Voider, 1, 0, 0, 5));
        Settlements.Add(new("Settle_3", FactionEnum.Byzeria, 0, 1, 0, 1));
        SortSettlements();
    }
    public void Update()
    /* 
    The Update Algorithm is outlined here
    1. Iterate through all settlements, update them, and add the Settlement's SellOrder to the goods sold
    2. Allocate Resources by sorting GoodsSold by the distance from the target settlement
    3. Iterate over all goods demanded and foreach good check [requirements] and if permitted sell it
    4. 
    */
    {
        foreach(Settlement settlement in Settlements)
        {
            settlement.Update();
            GoodsSold.Add(settlement.SellSurplus());
        }
        foreach(Settlement settlement in Settlements)
        {
            GoodsSold.Sort((a, b) =>
                {
                    decimal d1 = a.Location.GetDistanceBetween(settlement.Location);
                    decimal d2 = b.Location.GetDistanceBetween(settlement.Location);
                    return d1.CompareTo(d2);
                });
            
            foreach(var (good, demandQty) in settlement.DemandedGoods)
            {
                foreach(SellOrder sale in GoodsSold)
                {
                    if (sale.SupplyDict.TryGetValue(good, out decimal supplyQty))
                    {
                        decimal mp = settlement.GetMarketPrice(good, GoodsBasePrices[good]);
                        decimal distance = settlement.Location.GetDistanceBetween(sale.Location);
                        if (settlement.BuyConditions(mp, distance))
                        {
                            // BUY LOGIC
                        } 
                    }
                }
            }
        }
    }
    public void AddSettlement(Settlement settlement)
    {
        if (!Settlements.Contains(settlement))
        {
            Settlements.Add(settlement);
        }
    }
    private void SortSettlements()
    {
        Settlements.Sort((a, b) => b.BuyingPower.CompareTo(a.BuyingPower));
    }
}