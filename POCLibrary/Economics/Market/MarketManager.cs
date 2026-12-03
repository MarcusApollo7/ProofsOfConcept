using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using POCLibrary.Economics.EconMap;


namespace POCLibrary.Economics.Market;

public class MarketManager
{
    public int GameDay;
    public List<TradeGood> TradeGoods {get; }
    public List<Settlement> Settlements {get; }
    private List<Order> Orders = [];
    public List<Order> GoodsSold {
        get
        {
            List<Order> sales = [];
            foreach(Order order in Orders)
            {
                if (order.Selling)
                {
                    sales.Add(order);
                }
            }
            return sales;
        }
    }
    public List<Order> GoodsDemanded {
        get
        {
            List<Order> sales = [];
            foreach(Order order in Orders)
            {
                if (!order.Selling)
                {
                    sales.Add(order);
                }
            }
            return sales;
        }
    }
    public MarketManager(List<Settlement> settlements, List<TradeGood> tradeGoods)
    {
        Settlements = settlements;
        TradeGoods = tradeGoods;
    }
    public void Update()
    {
        foreach(Settlement settlement in Settlements)
        {
            settlement.Update();
            GoodsSold.Add(settlement.SellSurplus());
            GoodsDemanded.Add(settlement.DemandGoods());
        }
        SortSettlements();
        foreach(Settlement settlement in Settlements)
        {
            GoodsSold.Sort((a, b) =>
                {
                    decimal d1 = EconomicMap.GetDistanceBetween(a.Location, settlement);
                    decimal d2 = EconomicMap.GetDistanceBetween(b.Location, settlement);
                    return d1.CompareTo(d2);
                });
            
            foreach(var (good, demandQty) in settlement.DemandedGoods)
            {
                decimal boughtQty = 0;
                foreach(Order sale in GoodsSold)
                {
                    if (sale.SupplyDict.TryGetValue(good, out decimal supplyQty) && supplyQty > 0)
                    {
                        if (supplyQty >= demandQty)
                        {
                            boughtQty += demandQty;
                            sale.SupplyDict[good] -= demandQty;
                            settlement.BoughtGoods[good] = boughtQty;
                        }
                        else
                        {
                            boughtQty = supplyQty;
                            sale.SupplyDict[good] = 0;
                        }
                    }
                }
                if (boughtQty >= demandQty)
                {
                    Debug.WriteLine($"Bought Up Demand for {good} with {boughtQty}");
                    break;
                }
            }
        }
    }
    public override string ToString()
    {
        StringBuilder output = new();
        ComputeMarketPrices();
        foreach (TradeGood good in TradeGoods)
        {
            output.AppendLine($"{good.GoodType},{good.CurrentMarketPrice}");
        }
        return output.ToString();
    }
    public static bool GetGoodFromEnum(List<TradeGood> tradeGoods, GoodTypeEnum goodEnum, out TradeGood goodOut)
    {
        foreach (TradeGood good in tradeGoods)
        {
            if (good.GoodType == goodEnum)
            {
                goodOut = good;
                return true;
            }
        }
        goodOut = null;
        return false;
    }
    public void ComputeMarketPrices()
    {
        Dictionary<TradeGood, decimal> DemandQtys = [];
        Dictionary<TradeGood, decimal> SupplyQtys = [];
        foreach (Order order in Orders)
        {
            if (order.Selling)
                SupplyQtys = EconManager.AddDictionaries(SupplyQtys, order.SupplyDict);
            else
                DemandQtys = EconManager.AddDictionaries(DemandQtys, order.SupplyDict);
        }
        foreach(TradeGood good in TradeGoods)
        {
            decimal supply = SupplyQtys.GetValueOrDefault(good, 0);
            decimal demand = Math.Max(1, DemandQtys.GetValueOrDefault(good, 10));
            decimal ratio = demand / Math.Max(1, supply);
            decimal multipler = Math.Clamp(ratio, 0.35M, 3.5M);
            good.CurrentMarketPrice = good.BasePrice * multipler;
        }
    }
    private void SortSettlements()
    {
        Settlements.Sort((a, b) => b.BuyingPower.CompareTo(a.BuyingPower));
    }
}