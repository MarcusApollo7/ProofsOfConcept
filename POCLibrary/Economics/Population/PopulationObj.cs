using System.Collections.Generic;
using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.Population;

public class PopulationObj(int pop)
{
    private readonly FoodNeed FoodNeeds = new();
    private readonly LifesupportNeed LifesupportNeed = new();
    public int Population = pop;
    public Dictionary<TradeGood, decimal> ConsumeGoods(Dictionary<TradeGood, decimal> stockpile)
    {
        Dictionary<TradeGood, decimal> goodsConsumed = FoodNeeds.ConsumeNeed(stockpile, Population);
        Dictionary<TradeGood, decimal> lifesupportConsumed = LifesupportNeed.ConsumeNeed(stockpile, Population);
        goodsConsumed = EconManager.AddDictionaries(goodsConsumed, lifesupportConsumed);
        // Dictionary<TradeGood, decimal> clothingGoods = ConsumeClothingNeeds();

        return goodsConsumed;
    }
}



