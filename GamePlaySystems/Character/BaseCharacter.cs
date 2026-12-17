#nullable enable

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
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

public class BaseCharacter(string name, string spriteName, TextureAtlas atlas, TeamEnum team = TeamEnum.Party, string description = "") : ISelectable
{
    public string Name { get; set; } = name;
    public string Description { get; } = description;
    public SpriteComponent Sprite { get; set; } = atlas.CreateSpriteComponent(spriteName, BaseGameMap.Instance);
    public Point Location { get; private set; }
    public TeamEnum Team { get; private set; } = team;
    public CharacterDirection Facing { get; private set; } = CharacterDirection.Up;
    public float Health { get; private set; } = 30f;
    public bool IsAlive => Health > 0f;
    public bool HasAttackedThisTurn { get; private set; }
    public Func<int, int, bool>? CanEndMoveAt { get; set; }
    public Func<bool>? CanAcceptPlayerInput { get; set; }
    public event Action<BaseCharacter>? MoveAccepted;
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
    public List<Skill> Skills = [];
    private Dictionary<EquipableLocation, IInventoryItem> Equipped = new()
    {
        {  EquipableLocation.Head, null },
        {  EquipableLocation.Neck, null },
        {  EquipableLocation.Body, null },
        {  EquipableLocation.Left_Arm, null },
        {  EquipableLocation.Right_Arm, null },
        {  EquipableLocation.Left_Leg, null },
        {  EquipableLocation.Right_Leg, null },
        {  EquipableLocation.Feet, null },
        {  EquipableLocation.TwoHanded, null },
        {  EquipableLocation.Left_Hand, null },
        {  EquipableLocation.Right_Hand, null }
    };
    public int TilesPerMove { get; set; } = 3;
    private readonly Queue<TileLocation> _movementPath = new();
    private float _movementAccumulator;
    private InventoryBase Inventory { get; } = new();
    public List<TileLocation> ReachableTiles { get; private set; } = [];
    public bool HasMovedThisTurn { get; private set; }
    public bool IsMoving => _movementPath.Count > 0;
    public void ResetMovementForNewTurn()
    {
        HasMovedThisTurn = false;
        HasAttackedThisTurn = false;
    }
    public void RefreshReachableTiles()
    {
        ReachableTiles = SceneManager.Pathfinder.GetReachableTiles(
            new TileLocation(Location.X, Location.Y),
            TilesPerMove);

        ReachableTiles.RemoveAll(tile =>
            CanEndMoveAt?.Invoke(tile.X, tile.Y) == false);
    }
    public void Equip(ItemBase item, EquipableLocation location)
    {
        if (Equipped[location] == null)
        {
            Equipped[location] = item;
        }
        else
        {
            Inventory.AddItem(Equipped[location]);
            Equipped[location] = item;
        }
    }
    public void RotateLeft()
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
    public void RotateRight()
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
    public SelectionData GetSelectionData()
    {
        return new(Name, Description, [$"Location: {Location.X}, {Location.Y}", $"Health: {Health:0}"]);
    }
    public Attack? GetPrimaryAttack()
    {
        foreach (EquipableLocation location in new[]
        {
            EquipableLocation.Right_Hand,
            EquipableLocation.Left_Hand,
            EquipableLocation.TwoHanded
        })
        {
            if (Equipped[location] is IWeapon weapon && weapon.Attacks.Length > 0)
                return weapon.Attacks[0];
        }

        return null;
    }
    public void TakeDamage(float damage)
    {
        if (damage < 0f)
            throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be negative.");

        Health = Math.Max(0f, Health - damage);
    }
    internal void MarkAttackUsed()
    {
        HasAttackedThisTurn = true;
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
        if (Team != TeamEnum.Party || CanAcceptPlayerInput?.Invoke() != true || HasMovedThisTurn || !Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
            return;

        BaseGameMap map = Sprite.Map;
        Point mousePosition = Core.Input.Mouse.Position;
        Rectangle mapBounds = map.Rectangle;

        if (!mapBounds.Contains(mousePosition))
            return;
        List<TileLocation> reachable = SceneManager.Pathfinder.GetReachableTiles(
            new TileLocation(Location.X, Location.Y), TilesPerMove);
        int tileX = (int)((mousePosition.X - mapBounds.Left) / map.TileWidth);
        int tileY = (int)((mousePosition.Y - mapBounds.Top) / map.TileHeight);

        List<TileLocation>? path = SceneManager.Pathfinder.FindPath(
            new TileLocation(Location.X, Location.Y),
            new TileLocation(tileX, tileY));

        if (path == null)
            return;

        _movementPath.Clear();
        int moveLimit = TilesPerMove > 0 ? TilesPerMove : path.Count - 1;
        int stepsToMove = Math.Min(moveLimit, path.Count - 1);
        TileLocation endpoint = path[stepsToMove];

        if (CanEndMoveAt?.Invoke(endpoint.X, endpoint.Y) == false)
            return;

        _movementPath.Clear();
        for (int i = 1; i < path.Count && i <= moveLimit; i++)
            _movementPath.Enqueue(path[i]);
        if (_movementPath.Count > 0)
        {
            HasMovedThisTurn = true;
            MoveAccepted?.Invoke(this);
        }
        _movementAccumulator = 0f;
    }
    public bool TryMoveToward(BaseCharacter target)
    {
        if (HasMovedThisTurn || _movementPath.Count > 0)
            return false;

        List<TileLocation>? path = SceneManager.Pathfinder.FindPath(
            new TileLocation(Location.X, Location.Y),
            new TileLocation(target.Location.X, target.Location.Y));

        // A path includes both the NPC's tile and the player's tile.
        // Stop one tile short so the NPC doesn't overlap the player.
        if (path == null || path.Count <= 2)
            return false;

        int steps = Math.Min(
            TilesPerMove > 0 ? TilesPerMove : path.Count - 2,
            path.Count - 2);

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
    public void UpdateMovement(GameTime gameTime)
    {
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
