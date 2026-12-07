using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public interface IGUIComponent
{
    GUIComponent Parent { get;  }
    bool IsVisible { get; set; }
    Point LocalPosition { get; }
    Vector2 Size { get; }
    Rectangle Rectangle { get;  }
    Sprite Sprite { get; }
    List<GUIComponent> Children { get; }
    void Initialize();
    void Unload();
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    bool Hover();
}

public delegate void OnSelectEventHandler<SelectEventArgs>(GUIComponent sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message { get; init; } = message;
}

public abstract class GUIComponent: IGUIComponent
{
    public GUIComponent Parent { get; private set; }
    public bool IsVisible { get; set; } = true;
    public Point LocalPosition { get; protected set;  }
    public Vector2 Size { get; protected set; }
    public Rectangle Rectangle  
    {
        get
        {
            Point parentPOS = Parent?.Rectangle.Location ?? Point.Zero;
            Point parentSize = Parent?.Rectangle.Size ?? new(TheUnbornQueen.ScreenWidth, TheUnbornQueen.ScreenHeight);
            return new(parentPOS.X + LocalPosition.X, parentPOS.Y + LocalPosition.Y, (int)(Size.X * parentSize.X), (int)(Size.Y * parentSize.Y));
        } 
    }
    public Sprite Sprite { get; protected set; }
    public List<GUIComponent> Children { get; } = [];
    public GUIComponent()
    {
        Sprite = null;
        Parent = null;
        LocalPosition = Point.Zero;
        Size = new(TheUnbornQueen.ScreenWidth, TheUnbornQueen.ScreenHeight); 
    }
    public GUIComponent(Point position, Vector2 scale) : this()
    {
        OnSelect += SceneManager._inputHandler.SubscribeToSelect;
        LocalPosition = position;
        Size = scale;
    }
    public GUIComponent(GUIComponent parent, Point position, Vector2 scale) : this(position, scale)
    {
        Parent = parent;
    }
    public void AddChild(GUIComponent child)
    {
        child.Parent = this;
        Children.Add(child);
    }
    public virtual void Initialize()
    {
        foreach(GUIComponent child in Children)
        {
            child.Initialize();
        }
    }
    public virtual void Unload()
    {
        foreach (GUIComponent child in Children)
        {
            child.Unload();
        }
        Children.Clear();
    }
    public virtual void Update(GameTime gameTime)
    {
        if (!IsVisible) return;
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            Children[i].Update(gameTime);
        }
    }
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        if (!IsVisible) return;
        Sprite?.Draw(spriteBatch, Rectangle.Location.ToVector2());
        foreach (GUIComponent child in Children)
        {
            child.Draw(spriteBatch);
        }
    }
    public event OnSelectEventHandler<SelectEventArgs> OnSelect;
    protected virtual void Select()
    {
        if (Rectangle.Contains(Core.Input.Mouse.Position) && Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            SelectEventArgs args = new("Hello");
            OnSelect?.Invoke(this, args);
        }
    }
    public virtual bool Hover()
    {
        if (Rectangle.Contains(Core.Input.Mouse.CurrentState.Position))
        {
            return true;
        }
        else
            return false;
    }
}