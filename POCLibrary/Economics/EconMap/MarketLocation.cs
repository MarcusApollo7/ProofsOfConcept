using System;

namespace POCLibrary.Economics.EconMap;

public readonly record struct MarketLocation(decimal x, decimal y, decimal z)
{
    private readonly decimal X = x;
    private readonly decimal Y = y;
    private readonly decimal Z = z;
    public readonly decimal GetDistanceBetween(MarketLocation A)
    {
        return (decimal)Math.Sqrt(Math.Pow((double)(A.X - X), 2) + Math.Pow((double)(A.Y - Y), 2) + Math.Pow((double)(A.Z - Z), 2));
    }
}