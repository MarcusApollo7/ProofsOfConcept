using System.Collections.Generic;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.Combat.TurnLogic;
using TheUnbornQueen.GamePlaySystems.Character.Items;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.Graphics.ScreenElements;
using TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public abstract class BaseCombatant: CombatElement
{
    /// <summary>
    /// Name of BaseCombatant
    /// </summary>
    public string Name {get; set; }
    /// <summary>
    /// Team of the BaseCombatant
    /// </summary>
    public TeamEnum Team {get; set; }
    private readonly Stat Str;
    private readonly Stat Dex;
    private readonly Stat Eva;
    private readonly Stat Tgh;
    private InventoryBase Inventory {get; } = new();
    public CharacterDirection ActorDirection {get; set; }
    public float AttackRating
    {
        get
        {
            if (Equipped[EquipableLocation.Right_Hand] != null && Equipped[EquipableLocation.Right_Hand] is Weapon weapon)
            {
                float output = 0f;
                foreach(KeyValuePair<string, float> keyValue in weapon.WeaponStats)
                {
                    if (keyValue.Key == CharacterConstants.Str)
                    {
                        output += keyValue.Value * Str.Value;
                    }
                    if (keyValue.Key == CharacterConstants.Dex)
                    {
                        output += keyValue.Value * Dex.Value;
                    }
                }
                return output;
            }
            return 0;
        }
    }
    public AnimatedSprite AnimatedSprite {get
        {
            if (Sprite is AnimatedSprite animatedSprite)
                return animatedSprite;
            else
                throw new ArgumentException("Combatant Sprite must be Animated");
        } 
    }
    public override float DefenseRating {get; }
    private Dictionary<EquipableLocation, IInventoryItem> Equipped = new ()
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
    public int TilesPerMove {get; set; }
    public abstract MoveAction Move {get; }
    public PhantomElement Phantom {get; }
    public ConnectionLine PhantomLine {get; }
    public BaseCombatant(string SpriteName, string atlasName, float health, float str, float dex, float eva, float tgh, TileLocation tileLocation, IPathfinder pathfinder): base(SpriteName, atlasName, health, tileLocation)
    {
        Str = new(str, CharacterConstants.Str);
        Dex = new(dex, CharacterConstants.Dex);
        Eva = new(eva);
        Tgh = new(tgh);
        Phantom = new(tileLocation, SpriteName, atlasName);
        PhantomLine = new(5, Color.Black);
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        AnimatedSprite.Update(gameTime);
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        if (Phantom.TileLocation.X != TileLocation.X || Phantom.TileLocation.Y != TileLocation.Y)
        {
            PhantomLine.Draw(spriteBatch);
            Phantom.Draw(spriteBatch);
        }
        base.Draw(spriteBatch);
    }
    public void MoveToNewLocation(TileLocation newTileLocation)
    {
        if (newTileLocation != null)
        {
            TileLocation = newTileLocation;
            ScreenPosition = newTileLocation.ToScreenPosition();
            MovePhantomToNewLocation(newTileLocation);
        }
    }
    public void MovePhantomToNewLocation(TileLocation newTileLocation)
    {
        if (newTileLocation != null)
        {
            Phantom.TileLocation = newTileLocation;
            Phantom.ScreenPosition = newTileLocation.ToScreenPosition();
            // List<TileLocation> path = Pathfinder.FindPath(TileLocation, newTileLocation);
            // PhantomLine.SetSegments(path);
        }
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
}

public class PlayerCombatant: BaseCombatant
{
    public List<Attack> Attacks {get; }
    public override MoveAction Move { get; }
    public bool Moved {get; set; }= false;
    public bool Attacked {get; set; } = false;
    public PlayerCombatant(string SpriteName, string atlasName, float health, float str, float dex, float eva, float tgh, TileLocation tileLocation, IPathfinder pathfinder): base(SpriteName, atlasName, health, str, dex, eva, tgh, tileLocation, pathfinder)
    {
        Team = TeamEnum.Player;
        Attacks = [new BasicAttack(), new SwordHeavyAttack()];
        Move = new MoveAction(CombatConstants.PlayerMaxMoves);
    }
    public void ResetTurn()
    {
        Moved = false;
        Attacked = false;
    }
}

public abstract class NonPlayerCombatant: BaseCombatant
{
    public IActorRoutine ActorRoutine;
    public NonPlayerCombatant(string SpriteName, string atlasName, float health, float str, float dex, float eva, float tgh, TileLocation tileLocation, IPathfinder pathfinder): base(SpriteName, atlasName, health, str, dex, eva, tgh, tileLocation, pathfinder)
    {
        
    }
    public List<Act> TakeTurn(List<BaseCombatant> possibleTargets)
    {
        return ActorRoutine.TakeTurn(possibleTargets);
    }
}
public class BasicEnemy: NonPlayerCombatant
{
    public override MoveAction Move { get => ActorRoutine.Move;}
    public BasicEnemy(string SpriteName, string atlasName, float health, float str, float dex, float eva, float tgh, TileLocation tileLocation, IPathfinder pathfinder): base(SpriteName, atlasName, health, str, dex, eva, tgh, tileLocation, pathfinder)
    {
        Team = TeamEnum.Enemy;
        ActorRoutine = new BasicEnemyActor(this, CombatConstants.GruntMaxMoves);
    }
    public void MoveTowardTarget(CombatElement target)
    {
        
    }
}
