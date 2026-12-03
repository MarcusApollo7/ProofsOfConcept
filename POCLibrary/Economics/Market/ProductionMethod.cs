using System.Collections.Generic;

namespace POCLibrary.Economics.Market;

public readonly struct ProductionMethod(PMEnum pmenum, Dictionary<TradeGood, decimal> inputs, Dictionary<TradeGood, decimal> outputs)
{
    public readonly PMEnum PM = pmenum;
    public readonly Dictionary<TradeGood, decimal> Inputs = inputs;
    public readonly Dictionary<TradeGood, decimal> Outputs = outputs;
}

public enum PMEnum
{
    FarmBasic,
    FarmLivestockBasic,
    OrchardBasic
}
