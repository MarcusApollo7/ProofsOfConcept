using POCLibrary.Economics.EconMap;

namespace POCLibrary.Economics.Merchant;

public abstract class Merchant
{
    public MerchantFaction Faction {get; set;}
    public EconNode Location {get; set;}
}

public enum MerchantFaction
{
    Byzerian,
    Voider,
    Neutral
}