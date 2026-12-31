using System;
using System.Collections.Generic;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public sealed record EconomicTrade(
    string SellerNodeId,
    string BuyerNodeId,
    TradeGood Good,
    decimal Quantity,
    decimal UnitPrice,
    decimal RouteCost);

public sealed class EconomicTradeService
{
    public decimal MaximumRouteCost { get; }

    public EconomicTradeService(decimal maximumRouteCost = 1.5M)
    {
        if (maximumRouteCost < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumRouteCost), "Maximum route cost cannot be negative.");

        MaximumRouteCost = maximumRouteCost;
    }

    public IReadOnlyList<EconomicTrade> TradeAlongRoute(
        Settlement seller,
        Settlement buyer,
        decimal routeCost)
    {
        ArgumentNullException.ThrowIfNull(seller);
        ArgumentNullException.ThrowIfNull(buyer);

        if (routeCost < 0)
            throw new ArgumentOutOfRangeException(nameof(routeCost), "Route cost cannot be negative.");

        if (routeCost > MaximumRouteCost)
            return Array.Empty<EconomicTrade>();

        List<EconomicTrade> trades = [];
        foreach (TradeOrder order in seller.SellSurplus())
        {
            if (!buyer.HasDemandFor(order.Good))
                continue;

            decimal unitPrice = seller.GetLocalPrice(order.Good);
            decimal landedPrice = unitPrice * (1M + routeCost);
            if (landedPrice < 0)
                continue;

            decimal transferred = seller.TransferSurplusTo(buyer, order.Good);
            if (transferred <= 0)
                continue;

            trades.Add(new EconomicTrade(
                seller.NodeId,
                buyer.NodeId,
                order.Good,
                transferred,
                landedPrice,
                routeCost));
        }

        return trades;
    }
}
