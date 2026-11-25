using System;
using System.Diagnostics;
using POCLibrary.Combat.Logic;
using POCLibrary.Combat.Managers;
using POCLibrary.Combat.Stats;
using Microsoft.Xna.Framework;
using POCLibrary.Input;
using POCLibrary.Combat.Graphics.Basics;
using static POCLibrary.Core;

namespace POCLibrary.Combat.Graphics;

public interface ICombatElement
{
    Stat MaxHealth {get; }
    float CurHealth {get; set; }
    float DefenseRating {get; }
    bool IsDowned {get => CurHealth > 0;} 
    TileLocation TileLocation {get; set; }
    void ChangeHealth(float dmg);
}
public delegate void OnSelectEventHandler<SelectEventArgs>(CombatElement sender, SelectEventArgs e);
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
        OnSelect += CombatManager._inputHandler.SubscribeToSelect;
        Sprite.LayerDepth = Constants.CombatDepth;
    }
    public void ChangeHealth(float dmg)
    {
        Debug.WriteLine($"Oh No! Element has been hit for {-dmg} damage");
        CurHealth += dmg;
    }
    public event OnSelectEventHandler<SelectEventArgs> OnSelect;
    public void Select()
    {
        if (SpriteRectangle.Contains(Core.Input.Mouse.Position) && Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            SelectEventArgs args = new("Hell0");
            OnSelect?.Invoke(this, args);
        }
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Select();
    }
    public void ResetScreenPosition()
    {
        ScreenPosition = TileLocation.ToScreenPosition();
    }
}



