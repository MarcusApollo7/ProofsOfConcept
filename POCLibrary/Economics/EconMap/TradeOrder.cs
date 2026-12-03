using System.Collections.Generic;
using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.EconMap;

public struct TradeOrder
{
    public Dictionary<TradeGood, decimal> OrderDict {get; }
    public EconNode Origin {get; }
    public EconNode Destination {get; }
    public TradeOrder(Dictionary<TradeGood, decimal> orderDict, EconNode origin, EconNode destination)
    {

    }

}