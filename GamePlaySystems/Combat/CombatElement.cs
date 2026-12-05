using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Combat;

public interface ICombatElement
{
    Stat MaxHealth {get; }
    float CurHealth {get; set; }
    float DefenseRating {get; }
    bool IsDowned {get => CurHealth > 0;} 
    TileLocation TileLocation {get; set; }
    void ChangeHealth(float dmg);
}
public delegate void OnSelectEventHandler<SelectEventArgs>(ScreenElement sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message {get; init; } = message;
}
public abstract class CombatElement: ScreenElement, ICombatElement
{
    public Stat MaxHealth {get; }
    public float CurHealth {get; set; }
    public abstract float DefenseRating {get; }
    public bool IsDowned {get  => CurHealth < 0;}
    public TileLocation TileLocation {get; set; }
    public CombatElement(string name, string atlasName, float health, TileLocation tileLocation): base(tileLocation.ToScreenPosition(), name, atlasName)
    {
        MaxHealth = new(health);
        CurHealth = health;
        TileLocation = tileLocation;
        OnSelect += SceneManager._inputHandler.SubscribeToSelect;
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
    public void ResetScreenPosition()
    {
        ScreenPosition = TileLocation.ToScreenPosition();
    }
}



