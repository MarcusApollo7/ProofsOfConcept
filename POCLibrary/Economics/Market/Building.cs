using System.Collections.Generic;

namespace POCLibrary.Economics.Market;


public class Building(int level, ProductionMethod pm)
{
    private readonly int BuildingLevel = level;
    private ProductionMethod PM = pm;
    public Dictionary<TradeGood, decimal> InputQtys {
        get
        {
            Dictionary<TradeGood, decimal> output = [];
            foreach(var (good, qty) in PM.Inputs)
            {
                output[good] = qty * BuildingLevel;
            }
            return output;
        }
    }
    public Dictionary<TradeGood, decimal> OutputQtys {
        get 
        {
            Dictionary<TradeGood, decimal> output = [];
            foreach(var (good, qty) in PM.Inputs)
            {
                output[good] = qty * BuildingLevel;
            }
            return output;
        }
    }
    public void ChangePM(ProductionMethod new_pm)
    {
        PM = new_pm;
    }
}