using System.Collections.Generic;

namespace POCLibrary.Economics.Market;

public class MarketState
{
    public int TurnNum {get; }
    public List<Settlement> Settlements {get; set; }
}