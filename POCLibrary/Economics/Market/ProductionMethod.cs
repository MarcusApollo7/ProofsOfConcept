using System.Collections.Generic;

namespace POCLibrary.Economics.Market;

public struct ProductionMethod
{
    public readonly string PMName;
    public readonly Dictionary<GoodType, decimal> Inputs;
    public readonly Dictionary<GoodType, decimal> Outputs;
    public ProductionMethod()
    {
        Inputs = new();
        Outputs = new();
    }
}
