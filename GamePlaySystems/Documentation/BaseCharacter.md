# BaseCharacter
```c#
public sealed class BaseCharacter : ISelectable
```


## Properties
### Name
The Character's name. Used in the ui information shouldn't be used to identify the character.
```c#
public string Name {get; }
```
### Description
The Character's description. What is read in the compendium.
```c#
public string Description {get; }
```
### Sprite
The sprite used to draw the character. Left public in case we ever want to change it during runtime for whatever reason.
```c#
public SpriteComponent Sprite { get; }
```

### Location
The location of the character stored as a Point.

Note: x increases left to right but y increases top to bottom.
```c#
using Microsoft.Xna.Framework;

public Point Location {get; }
```

### CombatTeam
The team character is on. It is used in the combat system.
```c#
public enum TeamEnum
{
    Party,
    Enemy,
    Ally
}

public TeamEnum CombatTeam { get; set; }
```
### CharacterDirection
The direction the character is facing. Uses the CharacterDirection enum.
```c#
public enum CharacterDirection
{
    Up,
    Right,
    Down,
    Left
}

public CharacterDirection Facing { get; set; } = CharacterDirection.Up;
```
### Health
The character's health. Used in combat and elsewhere.
```c#
public float Health { get; }
```
### Skills
A list of skills that the character has. Skill, a engine specific class, is nested inside BaseCharacter. It is outlined below.
```c#
public List<Skill> Skills { get; } = [];
```
### Equipped
The locations that various items can be equipped. For more information see the item page: [Item](Item.md).
```c#
public Dictionary<EquipableLocation, IInventoryItem> Equipped { get; }
```
### Inventory
The Character's inventory. For more information see the item page: [Item](Item.md).
```c#
public InventoryBase Inventory { get; } = new();
```
### TilesPerMove
The number of tiles the character can move in a single combat turn.
```c#
public int TilesPerMove { get; set; } = 3;
```
## Methods
### Equip
Equips item to location.
```c#
public void Equip(ItemBase item, EquipableLocation location)
```
### TakeDamage
```c#
public void TakeDamage(float damage)
```
### MoveCharacter
```c#
public void MoveCharacter(int x, int y)
```
### GetAttack
Gets the attack stored at the specified index.
```c#
public Attack? GetAttack(int attackIndex)
```
### TakeDamage
Inflicts damage on character, if they die removes them from the scene.
```c#
public void TakeDamage(float damage)
```

### GetSelectionData
Implements ISelectable
```c#
public sealed record SelectionData(
    string Name,
    string Description,
    IReadOnlyList<string> OtherText);


public SelectionData GetSelectionData()
```
### HandleInput
Implements ISelectable
```c#
public void HandleInput()
```

