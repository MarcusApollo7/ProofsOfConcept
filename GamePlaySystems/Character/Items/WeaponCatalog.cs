using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using TheUnbornQueen.GamePlaySystems.Combat;

namespace TheUnbornQueen.GamePlaySystems.Character.Items;

public sealed class WeaponCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, Weapon> _weapons;

    private WeaponCatalog(Dictionary<string, Weapon> weapons)
    {
        _weapons = weapons;
    }

    public static WeaponCatalog Load(ContentManager content, string fileName, AttackCatalog attackCatalog)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(attackCatalog);

        string filePath = Path.Combine(content.RootDirectory, "Data", fileName);
        using Stream stream = TitleContainer.OpenStream(filePath);
        WeaponDefinition[] definitions = JsonSerializer.Deserialize<WeaponDefinition[]>(stream, SerializerOptions)
            ?? throw new InvalidDataException($"Weapon data file '{fileName}' must contain a JSON array.");

        Dictionary<string, Weapon> weapons = new(StringComparer.OrdinalIgnoreCase);
        foreach (WeaponDefinition definition in definitions)
        {
            Weapon weapon = CreateWeapon(definition, fileName, attackCatalog);
            if (!weapons.TryAdd(weapon.Id, weapon))
                throw new InvalidDataException($"Weapon data file '{fileName}' contains duplicate weapon ID '{weapon.Id}'.");
        }

        return new WeaponCatalog(weapons);
    }

    public Weapon Get(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _weapons.TryGetValue(id, out Weapon weapon)
            ? weapon
            : throw new KeyNotFoundException($"No weapon with ID '{id}' is present in this catalog.");
    }

    private static Weapon CreateWeapon(WeaponDefinition definition, string fileName, AttackCatalog attackCatalog)
    {
        if (definition == null)
            throw new InvalidDataException($"Weapon data file '{fileName}' contains a null weapon entry.");
        if (string.IsNullOrWhiteSpace(definition.Id))
            throw new InvalidDataException($"Weapon data file '{fileName}' contains a weapon without an ID.");
        if (string.IsNullOrWhiteSpace(definition.Name))
            throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' is missing its name.");
        if (definition.Stats == null)
            throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' is missing its stats.");
        foreach (KeyValuePair<string, float> stat in definition.Stats)
        {
            if (string.IsNullOrWhiteSpace(stat.Key) || !float.IsFinite(stat.Value))
                throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' has an invalid stat.");
        }
        if (definition.AttackIds == null || definition.AttackIds.Length == 0)
            throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' must reference at least one attack.");

        Attack[] attacks = new Attack[definition.AttackIds.Length];
        for (int i = 0; i < definition.AttackIds.Length; i++)
        {
            string attackId = definition.AttackIds[i];
            if (string.IsNullOrWhiteSpace(attackId))
                throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' has an empty attack ID.");

            try
            {
                attacks[i] = attackCatalog.Get(attackId);
            }
            catch (KeyNotFoundException exception)
            {
                throw new InvalidDataException($"Weapon '{definition.Id}' in '{fileName}' references unknown attack ID '{attackId}'.", exception);
            }
        }

        return new Weapon(
            definition.Id,
            definition.Name,
            definition.Description ?? string.Empty,
            attacks,
            new Dictionary<string, float>(definition.Stats, StringComparer.OrdinalIgnoreCase));
    }
}

internal sealed class WeaponDefinition
{
    public WeaponDefinition() { }

    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Dictionary<string, float> Stats { get; set; }
    public string[] AttackIds { get; set; }
}
