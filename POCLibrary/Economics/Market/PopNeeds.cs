using System.Collections.Generic;
using System.Diagnostics;

namespace POCLibrary.Economics.Market;

public class PopGoodNeed(decimal ideal, decimal max)
{
    public readonly decimal Ideal = ideal;
    public readonly decimal Max = max;
    public decimal BuyShare = ideal;
}

public abstract class PopNeed()
{
    public abstract Dictionary<GoodTypeEnum, PopGoodNeed> GoodNeeds {get;}
    protected readonly decimal Scalar = 2;
    public Dictionary<TradeGood, decimal> ConsumeNeed(Dictionary<TradeGood, decimal> stockpile, int population)
    {
        Dictionary<TradeGood, decimal> consumeGoods = [];
        if (population <= 0)
        {
            return consumeGoods;
        }

        foreach (var (good, need) in GoodNeeds)
        {
            if (!MarketManager.GetGoodFromEnum([.. stockpile.Keys], good, out TradeGood tradeGood))
            {
                continue;
            }

            decimal stock = stockpile[tradeGood];
            decimal demand = need.Ideal * population;
            need.BuyShare = stock >= demand ? need.Ideal : stock / population;
            consumeGoods[tradeGood] = need.BuyShare * population * Scalar;
            Debug.WriteLine($"{consumeGoods[tradeGood]} of {tradeGood}");
        }

        return consumeGoods;
    }
}
public class FoodNeed: PopNeed
{
    public override Dictionary<GoodTypeEnum, PopGoodNeed> GoodNeeds {get; } = new Dictionary<GoodTypeEnum, PopGoodNeed>{
        { GoodTypeEnum.Meat, new (0.2M, 0.6M) },
        { GoodTypeEnum.Grain, new (0.4M, 0.8M) },
        { GoodTypeEnum.Fruit, new (0.1M, 0.2M) },
        { GoodTypeEnum.Voidcatch, new (0.2M, 0.6M) },
        { GoodTypeEnum.Rations, new (0M, 1M) } 
    };
    
}
public class LifesupportNeed: PopNeed
{
    public override Dictionary<GoodTypeEnum, PopGoodNeed> GoodNeeds {get; } = new Dictionary<GoodTypeEnum, PopGoodNeed>
    {
        { GoodTypeEnum.Lifesupport, new (0M, 1M) }
    };
}
public enum PopNeedType
{
    Food,
    Lifesupport,
    Shelter,
    Healthcare,
    Clothing,
    Cultural,
    Intoxicants,
    Stimulatant,
    Household
}