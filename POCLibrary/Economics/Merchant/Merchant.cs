using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.Merchant;

public abstract class Merchant
{
    public MerchantFaction Faction {get; set;}
    public MarketLocation Location {get; set;}
}

public enum MerchantFaction
{
    Byzerian,
    Voider,
    Neutral
}