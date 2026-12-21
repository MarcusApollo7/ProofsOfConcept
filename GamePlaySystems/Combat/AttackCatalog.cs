using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public sealed class AttackCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, Attack> _attacks;

    private AttackCatalog(Dictionary<string, Attack> attacks)
    {
        _attacks = attacks;
    }

    public static AttackCatalog Load(ContentManager content, string fileName)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        string filePath = Path.Combine(content.RootDirectory, "Data", fileName);
        using Stream stream = TitleContainer.OpenStream(filePath);
        AttackDefinition[] definitions = JsonSerializer.Deserialize<AttackDefinition[]>(stream, SerializerOptions)
            ?? throw new InvalidDataException($"Attack data file '{fileName}' must contain a JSON array.");

        Dictionary<string, Attack> attacks = new(StringComparer.OrdinalIgnoreCase);
        foreach (AttackDefinition definition in definitions)
        {
            Attack attack = CreateAttack(definition, fileName);
            if (!attacks.TryAdd(attack.Id, attack))
                throw new InvalidDataException($"Attack data file '{fileName}' contains duplicate attack ID '{attack.Id}'.");
        }

        return new AttackCatalog(attacks);
    }

    public Attack Get(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _attacks.TryGetValue(id, out Attack attack)
            ? attack
            : throw new KeyNotFoundException($"No attack with ID '{id}' is present in this catalog.");
    }

    private static Attack CreateAttack(AttackDefinition definition, string fileName)
    {
        if (definition == null)
            throw new InvalidDataException($"Attack data file '{fileName}' contains a null attack entry.");
        if (string.IsNullOrWhiteSpace(definition.Id))
            throw new InvalidDataException($"Attack data file '{fileName}' contains an attack without an ID.");
        if (string.IsNullOrWhiteSpace(definition.Name))
            throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' is missing its name.");
        if (string.IsNullOrWhiteSpace(definition.Effect) ||
            !Enum.TryParse(definition.Effect, true, out ActionEffect effect) ||
            !Enum.IsDefined(effect))
        {
            throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' has an unknown effect.");
        }
        if (!float.IsFinite(definition.BaseStrength))
            throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' has an invalid base strength.");
        if (definition.Pattern == null || definition.Pattern.Length == 0)
            throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' must define a pattern.");

        Dictionary<Point, float> pattern = [];
        foreach (AttackPatternPoint point in definition.Pattern)
        {
            if (point == null || !float.IsFinite(point.Multiplier))
                throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' has an invalid pattern point.");

            Point location = new(point.X, point.Y);
            if (!pattern.TryAdd(location, point.Multiplier))
                throw new InvalidDataException($"Attack '{definition.Id}' in '{fileName}' contains a duplicate pattern point.");
        }

        Attack attack = new(
            definition.Name,
            definition.Description ?? string.Empty,
            effect,
            definition.BaseStrength,
            pattern)
        {
            Id = definition.Id
        };
        return attack;
    }
}

internal sealed class AttackDefinition
{
    public AttackDefinition() { }

    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Effect { get; set; }
    public float BaseStrength { get; set; }
    public AttackPatternPoint[] Pattern { get; set; }
}

internal sealed class AttackPatternPoint
{
    public AttackPatternPoint() { }

    public int X { get; set; }
    public int Y { get; set; }
    public float Multiplier { get; set; }
}
