using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public interface IGUIComponent
{
    GUIComponent Parent { get;  }
    bool IsVisible { get; set; }
    Point LocalPosition { get; }
    Point Size { get; }
    Rectangle Rectangle { get;  }
    Sprite Sprite { get; }
    List<GUIComponent> Children { get; }
    void Initialize();
    void Unload();
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
    void Hover();
}

public delegate void OnSelectEventHandler<SelectEventArgs>(GUIComponent sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message { get; init; } = message;
}

public abstract class GUIComponent: IGUIComponent
{
    public GUIComponent Parent { get; private set; }
    public bool IsVisible { get; set; }
    public Point LocalPosition { get; protected set;  }
    public Point Size { get; protected set; }
    public Rectangle Rectangle  
    {
        get
        {
            Point parentPOS = Parent?.Rectangle.Location ?? Point.Zero;
            return new(parentPOS.X + LocalPosition.X, parentPOS.Y + LocalPosition.Y, Size.X, Size.Y);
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
    public GUIComponent(Point position, Point dimensions) : this()
    {
        OnSelect += SceneManager._inputHandler.SubscribeToSelect;
        LocalPosition = position;
        Size = dimensions;
    }
    public GUIComponent(GUIComponent parent, Point position, Point dimensions) : this(position, dimensions)
    {
        Parent = parent;
        LocalPosition = position;
        Size = dimensions;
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
    public virtual void Hover()
    {
        if (Rectangle.Contains(Core.Input.Mouse.CurrentState.Position))
        {
            Sprite.Color = Color.Green;
        }
        else
            Sprite.Color = Color.White;
    }
}