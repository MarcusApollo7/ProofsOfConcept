namespace POCLibrary.Economics.Market;

public enum GoodType
{
    Grain,
    Meat,
    Voidcatch,
    Ration,
    Wine,
    Beer,
    Liquor,
    MoraleRations,
    Tools
}
public static class BasePrice
{
    public const decimal Grain = 1;
    public const decimal Meat = 2;
    public const decimal Voidcatch = 1.5M;
    public const decimal Ration = .5M;
    public const decimal Wine = 3;
    public const decimal Beer = 2.5M;
    public const decimal Liquor = 4;
    public const decimal MoraleRations = 1.5M;
    public const decimal Tools = 5;
}

public static class CargoCapacity
{
    public const decimal Grain = 1;
    public const decimal Meat = 1;
    public const decimal Voidcatch = 1;
    public const decimal Ration = .1M;
    public const decimal Wine = 3;
    public const decimal Beer = 2.5M;
    public const decimal Liquor = 4;
    public const decimal MoraleRations = 1.5M;
    public const decimal Tools = 5;
}
