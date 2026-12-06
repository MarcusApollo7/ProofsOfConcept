using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public interface ICombatElement
{
    Sprite Sprite { get; }
    Stat MaxHealth {get; }
    float CurHealth {get; set; }
    float DefenseRating {get; }
    bool IsDowned { get; }
    TileLocation TileLocation {get; set; }
    void ChangeHealth(float dmg);
}
public abstract class CombatElement: GUIComponent, ICombatElement
{
    public Stat MaxHealth {get; }
    public float CurHealth {get; set; }
    public abstract float DefenseRating {get; }
    public bool IsDowned {get  => CurHealth <= 0;}
    public TileLocation TileLocation {get; set; }
    public CombatElement(float health, TileLocation tileLocation): base()
    {
        MaxHealth = new(health);
        CurHealth = health;
        TileLocation = tileLocation;
        Sprite.LayerDepth = GameGraphicsConstants.CombatDepth;
    }
    public void ChangeHealth(float dmg)
    {
        Debug.WriteLine($"Oh No! Element has been hit for {-dmg} damage");
        CurHealth += dmg;
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }
}



