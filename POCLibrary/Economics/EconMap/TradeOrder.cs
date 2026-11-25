using System.Collections.Generic;
using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.EconMap;

public struct TradeOrder
{
    public Dictionary<GoodType, decimal> OrderDict {get; }
    public MarketLocation Location {get; }
    public TradeOrder(Dictionary<GoodType, decimal> orderDict, MarketLocation origin, MarketLocation destination)
    {

    }

}