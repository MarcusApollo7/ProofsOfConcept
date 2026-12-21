using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.Character.Items;

namespace TheUnbornQueen.GamePlaySystems.Character;

public sealed class CharacterCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly Dictionary<string, BaseCharacter> _characters;

    private CharacterCatalog(Dictionary<string, BaseCharacter> characters)
    {
        _characters = characters;
    }

    public IEnumerable<BaseCharacter> Characters => _characters.Values;

    public static CharacterCatalog Load(
        ContentManager content,
        string fileName,
        TextureAtlas atlas,
        WeaponCatalog weaponCatalog)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(atlas);
        ArgumentNullException.ThrowIfNull(weaponCatalog);

        string filePath = Path.Combine(content.RootDirectory, "Data", fileName);
        using Stream stream = TitleContainer.OpenStream(filePath);
        CharacterDefinition[] definitions = JsonSerializer.Deserialize<CharacterDefinition[]>(stream, SerializerOptions)
            ?? throw new InvalidDataException($"Character data file '{fileName}' must contain a JSON array.");

        Dictionary<string, BaseCharacter> characters = new(StringComparer.OrdinalIgnoreCase);
        foreach (CharacterDefinition definition in definitions)
        {
            BaseCharacter character = CreateCharacter(definition, fileName, atlas, weaponCatalog);
            if (!characters.TryAdd(definition.Id, character))
                throw new InvalidDataException($"Character data file '{fileName}' contains duplicate character ID '{definition.Id}'.");
        }

        return new CharacterCatalog(characters);
    }

    public BaseCharacter Get(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _characters.TryGetValue(id, out BaseCharacter character)
            ? character
            : throw new KeyNotFoundException($"No character with ID '{id}' is present in this catalog.");
    }

    private static BaseCharacter CreateCharacter(
        CharacterDefinition definition,
        string fileName,
        TextureAtlas atlas,
        WeaponCatalog weaponCatalog)
    {
        if (definition == null)
            throw new InvalidDataException($"Character data file '{fileName}' contains a null character entry.");
        if (string.IsNullOrWhiteSpace(definition.Id))
            throw new InvalidDataException($"Character data file '{fileName}' contains a character without an ID.");
        if (string.IsNullOrWhiteSpace(definition.Name))
            throw new InvalidDataException($"Character '{definition.Id}' in '{fileName}' is missing its name.");
        if (string.IsNullOrWhiteSpace(definition.SpriteName))
            throw new InvalidDataException($"Character '{definition.Id}' in '{fileName}' is missing its sprite name.");
        if (string.IsNullOrWhiteSpace(definition.Team) ||
            !Enum.TryParse(definition.Team, true, out TeamEnum team) ||
            !Enum.IsDefined(team))
        {
            throw new InvalidDataException($"Character '{definition.Id}' in '{fileName}' has an invalid team.");
        }

        BaseCharacter character = new(
            definition.Name,
            definition.SpriteName,
            atlas,
            team,
            definition.Description ?? string.Empty);
        character.MoveCharacter(definition.X, definition.Y);

        if (definition.Equipment == null)
            return character;

        foreach (CharacterEquipmentDefinition equipment in definition.Equipment)
        {
            if (equipment == null || string.IsNullOrWhiteSpace(equipment.WeaponId))
                throw new InvalidDataException($"Character '{definition.Id}' in '{fileName}' has invalid equipment.");
            if (string.IsNullOrWhiteSpace(equipment.Location) ||
                !Enum.TryParse(equipment.Location, true, out EquipableLocation location) ||
                !Enum.IsDefined(location))
            {
                throw new InvalidDataException($"Character '{definition.Id}' in '{fileName}' has an invalid equipment location.");
            }

            Weapon weapon;
            try
            {
                weapon = weaponCatalog.Get(equipment.WeaponId);
            }
            catch (KeyNotFoundException exception)
            {
                throw new InvalidDataException(
                    $"Character '{definition.Id}' in '{fileName}' references unknown weapon ID '{equipment.WeaponId}'.",
                    exception);
            }

            character.Equip(weapon, location);
        }

        return character;
    }
}

internal sealed class CharacterDefinition
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string SpriteName { get; set; }
    public string Team { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public CharacterEquipmentDefinition[] Equipment { get; set; }
}

internal sealed class CharacterEquipmentDefinition
{
    public string WeaponId { get; set; }
    public string Location { get; set; }
}
