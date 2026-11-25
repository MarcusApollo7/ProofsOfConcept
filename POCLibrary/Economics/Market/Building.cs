using System.Collections.Generic;

namespace POCLibrary.Economics.Market;


public abstract class Building
{
    public int BuildingLevel;
    public abstract ProductionMethod PM {get; }
    public Dictionary<GoodType, decimal> Inputs {get => PM.Inputs; }
    public Dictionary<GoodType, decimal> Outputs {get => PM.Outputs; }
}