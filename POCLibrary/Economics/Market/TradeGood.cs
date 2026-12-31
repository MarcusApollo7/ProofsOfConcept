namespace POCLibrary.Economics.Market;

public class TradeGood(GoodTypeEnum name, decimal basePrice, decimal cargoCost)
{
    public GoodTypeEnum GoodType = name;
    public decimal BasePrice = basePrice;
    public decimal CargoCost = cargoCost;
    public decimal CurrentMarketPrice {get; set; } = basePrice;
}

public enum GoodTypeEnum
{
    Iron,
    Copper,
    Alum,
    Sulfur,
    RareMetals,
    Gold,
    Silver,
    Litonium,
    Gems,
    Stone,
    Grain,
    Fruit,
    Meat,
    Voidcatch,
    Rations,
    Beer,
    Wine,
    Liquor,
    Tools,
    Weapons,
    Jewelry,
    FiberCrops,
    Wool,
    Silk,
    Cloth,
    FineCloth,
    Steel,
    Pottery,
    LuxPottery,
    Electronics,
    Leather,
    Slaves,
    Lifesupport
}