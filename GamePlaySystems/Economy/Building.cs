using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public sealed class Building
{
    private ProductionMethod _productionMethod;

    public int Level { get; }
    public ProductionMethod ProductionMethod => _productionMethod;

    public IReadOnlyDictionary<TradeGood, decimal> InputQtys => Scale(_productionMethod.Inputs);
    public IReadOnlyDictionary<TradeGood, decimal> OutputQtys => Scale(_productionMethod.Outputs);

    public Building(int level, ProductionMethod productionMethod)
    {
        if (level <= 0)
            throw new ArgumentOutOfRangeException(nameof(level), "Building level must be greater than zero.");

        Level = level;
        _productionMethod = productionMethod ?? throw new ArgumentNullException(nameof(productionMethod));
    }

    public void ChangePM(ProductionMethod newProductionMethod)
    {
        _productionMethod = newProductionMethod ?? throw new ArgumentNullException(nameof(newProductionMethod));
    }

    private IReadOnlyDictionary<TradeGood, decimal> Scale(IReadOnlyDictionary<TradeGood, decimal> quantities)
    {
        Dictionary<TradeGood, decimal> scaled = new(quantities.Count);
        foreach ((TradeGood good, decimal quantity) in quantities)
            scaled.Add(good, quantity * Level);

        return new ReadOnlyDictionary<TradeGood, decimal>(scaled);
    }
}

public sealed class ProductionMethod
{
    public PMEnum Id { get; }
    public IReadOnlyDictionary<TradeGood, decimal> Inputs { get; }
    public IReadOnlyDictionary<TradeGood, decimal> Outputs { get; }

    public ProductionMethod(
        PMEnum id,
        IReadOnlyDictionary<TradeGood, decimal> inputs,
        IReadOnlyDictionary<TradeGood, decimal> outputs)
    {
        if (!Enum.IsDefined(id))
            throw new ArgumentOutOfRangeException(nameof(id), "Unknown production method.");

        Id = id;
        Inputs = CopyAndValidate(inputs, nameof(inputs));
        Outputs = CopyAndValidate(outputs, nameof(outputs));
    }

    private static IReadOnlyDictionary<TradeGood, decimal> CopyAndValidate(
        IReadOnlyDictionary<TradeGood, decimal> quantities,
        string parameterName)
    {
        ArgumentNullException.ThrowIfNull(quantities, parameterName);

        Dictionary<TradeGood, decimal> copy = new(quantities.Count);
        foreach ((TradeGood good, decimal quantity) in quantities)
        {
            ArgumentNullException.ThrowIfNull(good, parameterName);
            if (quantity < 0)
                throw new ArgumentOutOfRangeException(parameterName, "Production quantities cannot be negative.");

            copy.Add(good, quantity);
        }

        return new ReadOnlyDictionary<TradeGood, decimal>(copy);
    }
}

public enum PMEnum
{
    FarmBasic,
    FarmLivestockBasic,
    OrchardBasic
}
