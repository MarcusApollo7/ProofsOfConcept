using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public sealed record TradeGood(GoodTypeEnum Type, decimal BasePrice, decimal CargoCost);

public sealed class TradeGoodCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<GoodTypeEnum, TradeGood> _goods;

    private TradeGoodCatalog(Dictionary<GoodTypeEnum, TradeGood> goods)
    {
        _goods = goods;
    }

    public IReadOnlyCollection<TradeGood> Goods => _goods.Values;

    public static TradeGoodCatalog Load(ContentManager content, string fileName)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string filePath = Path.Combine(content.RootDirectory, "Data", fileName);
        using Stream stream = TitleContainer.OpenStream(filePath);
        TradeGoodDefinition[] definitions = JsonSerializer.Deserialize<TradeGoodDefinition[]>(stream, SerializerOptions)
            ?? throw new InvalidDataException($"Trade good data file '{fileName}' must contain a JSON array.");

        Dictionary<GoodTypeEnum, TradeGood> goods = [];
        foreach (TradeGoodDefinition definition in definitions)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.GoodType) ||
                !Enum.TryParse(definition.GoodType, true, out GoodTypeEnum type) ||
                !Enum.IsDefined(type))
            {
                throw new InvalidDataException($"Trade good data file '{fileName}' contains an unknown or missing good type.");
            }
            if (definition.BasePrice < 0 || definition.CargoCost < 0)
                throw new InvalidDataException($"Trade good '{definition.GoodType}' in '{fileName}' has a negative price or cargo cost.");

            TradeGood good = new(type, definition.BasePrice, definition.CargoCost);
            if (!goods.TryAdd(type, good))
                throw new InvalidDataException($"Trade good data file '{fileName}' contains duplicate type '{definition.GoodType}'.");
        }

        return new TradeGoodCatalog(goods);
    }

    public TradeGood Get(GoodTypeEnum type)
    {
        return _goods.TryGetValue(type, out TradeGood good)
            ? good
            : throw new KeyNotFoundException($"No trade good of type '{type}' is present in this catalog.");
    }
}

internal sealed class TradeGoodDefinition
{
    public string GoodType { get; set; }
    public decimal BasePrice { get; set; }
    public decimal CargoCost { get; set; }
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
    Lifesupport,
    Water,
    Oxygen
}
