#nullable enable

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character.Items;
using TheUnbornQueen.GamePlaySystems.Combat;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Character;

public enum TeamEnum
{
    Party,
    Enemy,
    Ally
}

public enum CharacterDirection
{
    Up,
    Right,
    Down,
    Left
}

public class BaseCharacter : ISelectable
{
    private static readonly EquipableLocation[] WeaponSlotPriority =
    [
        EquipableLocation.Right_Hand,
        EquipableLocation.Left_Hand,
        EquipableLocation.TwoHanded
    ];

    private readonly Dictionary<EquipableLocation, IInventoryItem?> _equipped = new()
    {
        { EquipableLocation.Head, null },
        { EquipableLocation.Neck, null },
        { EquipableLocation.Body, null },
        { EquipableLocation.Chest, null },
        { EquipableLocation.Abdomen, null },
        { EquipableLocation.Left_Arm, null },
        { EquipableLocation.Right_Arm, null },
        { EquipableLocation.Left_Leg, null },
        { EquipableLocation.Right_Leg, null },
        { EquipableLocation.Feet, null },
        { EquipableLocation.TwoHanded, null },
        { EquipableLocation.Left_Hand, null },
        { EquipableLocation.Right_Hand, null }
    };

    public BaseCharacter(
        string name,
        string spriteName,
        TextureAtlas atlas,
        TeamEnum team = TeamEnum.Party,
        string description = "")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(spriteName);
        ArgumentNullException.ThrowIfNull(atlas);
        if (!Enum.IsDefined(team))
            throw new ArgumentOutOfRangeException(nameof(team), "Unknown character team.");

        Name = name;
        Description = description ?? string.Empty;
        Sprite = atlas.CreateSpriteComponent(spriteName, BaseGameMap.Instance);
        CombatTeam = team;
        Equipped = new ReadOnlyDictionary<EquipableLocation, IInventoryItem?>(_equipped);
    }

    public string Name { get; private set; }
    public string Description { get; private set; }
    public SpriteComponent Sprite { get; }
    public Point Location { get; private set; }
    private TeamEnum _combatTeam;
    private CharacterDirection _facing = CharacterDirection.Up;
    private int _tilesPerMove = 3;

    public TeamEnum CombatTeam
    {
        get => _combatTeam;
        set
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(value), "Unknown character team.");
            _combatTeam = value;
        }
    }

    public CharacterDirection Facing
    {
        get => _facing;
        set
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(value), "Unknown character direction.");
            _facing = value;
        }
    }
    public float Health { get; private set; } = 30f;
    internal bool IsAlive => Health > 0f;
    internal bool HasAttackedThisTurn { get; private set; }
    internal Func<int, int, bool>? CanEndMoveAt { get; set; }
    internal Func<bool>? CanAcceptPlayerInput { get; set; }
    internal event Action<BaseCharacter>? MoveAccepted;
    public class Skill(BaseCharacter character)
    {
        private BaseCharacter Character = character;
        public SkillTypes SkillName;
        public string SkillDescription = "";
        private readonly Dictionary<AttributeType, float> ScalingDictionary = [];
        private readonly List<SkillModifier> _modifiers = [];
        public float ComputeSkillValue()
        {
            float value = 0;
            foreach (var (attribute, scaleFactor) in ScalingDictionary)
            {
                Character.AttributesValues.TryGetValue(attribute, out float attributeValue);
                value += attributeValue * scaleFactor;
            }
            foreach(SkillModifier modifier in _modifiers)
            {
                value = modifier.ApplyModifier(value);
            }
            return value;
        }
    }
    private readonly Dictionary<AttributeType, float> AttributesValues = [];
    public List<Skill> Skills { get; } = [];
    public int TilesPerMove
    {
        get => _tilesPerMove;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Tiles per move must be greater than zero.");
            _tilesPerMove = value;
        }
    }
    private readonly Queue<TileLocation> _movementPath = new();
    private float _movementAccumulator;
    public InventoryBase Inventory { get; } = new();
    public IReadOnlyDictionary<EquipableLocation, IInventoryItem?> Equipped { get; }
    internal List<TileLocation> ReachableTiles { get; private set; } = [];
    internal bool HasMovedThisTurn { get; private set; }
    internal bool IsMoving => _movementPath.Count > 0;

    public bool TryEquip(IInventoryItem item, EquipableLocation location)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!Enum.IsDefined(location))
            throw new ArgumentOutOfRangeException(nameof(location), "Unknown equipment location.");

        IInventoryItem? currentlyEquipped = _equipped[location];
        if (ReferenceEquals(item, currentlyEquipped))
            return true;

        foreach ((EquipableLocation equippedLocation, IInventoryItem? equippedItem) in _equipped)
        {
            if (equippedLocation != location && ReferenceEquals(item, equippedItem))
                return false;
        }

        bool removedFromInventory = Inventory.ContainsItem(item);
        if (removedFromInventory && !Inventory.RemoveItem(item))
            return false;

        if (currentlyEquipped != null && !Inventory.TryAddItem(currentlyEquipped))
        {
            if (removedFromInventory)
                Inventory.TryAddItem(item);
            return false;
        }

        _equipped[location] = item;
        return true;
    }

    public void Equip(IInventoryItem item, EquipableLocation location)
    {
        if (!TryEquip(item, location))
            throw new InvalidOperationException("The item cannot be equipped because the target slot or inventory is unavailable.");
    }

    public bool TryUnequip(EquipableLocation location)
    {
        if (!Enum.IsDefined(location))
            throw new ArgumentOutOfRangeException(nameof(location), "Unknown equipment location.");

        IInventoryItem? item = _equipped[location];
        if (item == null || !Inventory.TryAddItem(item))
            return false;

        _equipped[location] = null;
        return true;
    }

    public SelectionData GetSelectionData()
    {
        return new(Name, Description, [$"Location: {Location.X}, {Location.Y}", $"Health: {Health:0}"]);
    }
    public Attack? GetAttack()
    {
        foreach (EquipableLocation location in WeaponSlotPriority)
        {
            if (_equipped[location] is IWeapon weapon && weapon.Attacks.Length > 0)
                return weapon.Attacks[0];
        }

        return null;
    }
    public void TakeDamage(float damage)
    {
        if (!float.IsFinite(damage) || damage < 0f)
            throw new ArgumentOutOfRangeException(nameof(damage), "Damage must be finite and non-negative.");

        Health = Math.Max(0f, Health - damage);
        if (!IsAlive)
        {
            _movementPath.Clear();
            _movementAccumulator = 0f;
            ReachableTiles.Clear();
            Sprite.IsVisible = false;
        }
    }
    /// <summary>
    /// Moves the character to a specified location on the map.
    /// </summary>
    /// <param name="x">The horizontal coordinate of the new location.</param>
    /// <param name="y">The vertical coordinate of the new location.</param>
    public void MoveCharacter(int x, int y)
    {
        Location = new(x, y);
        Sprite.Move(x, y);
    }
    public void HandleInput()
    {
        if (!IsAlive || CombatTeam != TeamEnum.Party || CanAcceptPlayerInput?.Invoke() != true || HasMovedThisTurn || !Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
            return;

        BaseGameMap map = Sprite.Map;
        Point mousePosition = Core.Input.Mouse.Position;
        Rectangle mapBounds = map.Rectangle;

        if (!mapBounds.Contains(mousePosition))
            return;
        int tileX = (int)((mousePosition.X - mapBounds.Left) / map.TileWidth);
        int tileY = (int)((mousePosition.Y - mapBounds.Top) / map.TileHeight);

        List<TileLocation>? path = SceneManager.Pathfinder.FindPath(
            new TileLocation(Location.X, Location.Y),
            new TileLocation(tileX, tileY));

        if (path == null)
            return;

        int stepsToMove = Math.Min(TilesPerMove, path.Count - 1);
        TileLocation endpoint = path[stepsToMove];

        if (CanEndMoveAt?.Invoke(endpoint.X, endpoint.Y) == false)
            return;

        for (int i = 1; i < path.Count && i <= stepsToMove; i++)
            _movementPath.Enqueue(path[i]);
        if (_movementPath.Count > 0)
        {
            HasMovedThisTurn = true;
            MoveAccepted?.Invoke(this);
        }
        _movementAccumulator = 0f;
    }
    internal void ResetMovementForNewTurn()
    {
        HasMovedThisTurn = false;
        HasAttackedThisTurn = false;
    }
    internal void RefreshReachableTiles()
    {
        if (!IsAlive)
        {
            ReachableTiles.Clear();
            return;
        }

        ReachableTiles = SceneManager.Pathfinder.GetReachableTiles(
            new TileLocation(Location.X, Location.Y),
            TilesPerMove);

        ReachableTiles.RemoveAll(tile =>
            CanEndMoveAt?.Invoke(tile.X, tile.Y) == false);
    }
    internal void RotateLeft()
    {
        Facing = Facing switch
        {
            CharacterDirection.Up => CharacterDirection.Left,
            CharacterDirection.Left => CharacterDirection.Down,
            CharacterDirection.Down => CharacterDirection.Right,
            CharacterDirection.Right => CharacterDirection.Up,
            _ => Facing
        };
    }
    internal void RotateRight()
    {
        Facing = Facing switch
        {
            CharacterDirection.Up => CharacterDirection.Right,
            CharacterDirection.Right => CharacterDirection.Down,
            CharacterDirection.Down => CharacterDirection.Left,
            CharacterDirection.Left => CharacterDirection.Up,
            _ => Facing
        };
    }
    internal void MarkAttackUsed()
    {
        HasAttackedThisTurn = true;
    }
    internal void FaceToward(BaseCharacter target)
    {
        if (!IsAlive || !target.IsAlive)
            return;

        Point direction = target.Location - Location;
        if (direction == Point.Zero)
            return;

        Facing = Math.Abs(direction.X) > Math.Abs(direction.Y)
            ? (direction.X > 0 ? CharacterDirection.Right : CharacterDirection.Left)
            : (direction.Y > 0 ? CharacterDirection.Down : CharacterDirection.Up);
    }
    internal bool TryMoveToward(BaseCharacter target)
    {
        if (!IsAlive || !target.IsAlive || HasMovedThisTurn || _movementPath.Count > 0)
            return false;

        List<TileLocation>? path = SceneManager.Pathfinder.FindPath(
            new TileLocation(Location.X, Location.Y),
            new TileLocation(target.Location.X, target.Location.Y));

        // A path includes both the NPC's tile and the player's tile.
        // Stop one tile short so the NPC doesn't overlap the player.
        if (path == null || path.Count <= 2)
            return false;

        int steps = Math.Min(TilesPerMove, path.Count - 2);

        for (int i = 1; i <= steps; i++)
        {
            TileLocation next = path[i];

            // Don't walk onto another character's tile.
            if (CanEndMoveAt?.Invoke(next.X, next.Y) == false)
                break;

            _movementPath.Enqueue(next);
        }

        if (_movementPath.Count == 0)
            return false;

        _movementAccumulator = 0f;
        HasMovedThisTurn = true;
        return true;
    }
    internal void UpdateMovement(GameTime gameTime)
    {
        if (!IsAlive)
        {
            _movementPath.Clear();
            return;
        }

        _movementAccumulator += (float)gameTime.ElapsedGameTime.TotalSeconds;
        while (_movementAccumulator >= 0.12f && _movementPath.Count > 0)
        {
            _movementAccumulator -= 0.12f;
            TileLocation next = _movementPath.Dequeue();
            UpdateFacing(next.X - Location.X, next.Y - Location.Y);
            MoveCharacter(next.X, next.Y);
        }
    }
    private void UpdateFacing(int deltaX, int deltaY)
    {
        if (Math.Abs(deltaX) > Math.Abs(deltaY))
            Facing = deltaX > 0 ? CharacterDirection.Right : CharacterDirection.Left;
        else if (deltaY != 0)
            Facing = deltaY > 0 ? CharacterDirection.Down : CharacterDirection.Up;
    }   
}
