using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;


public enum SizeMode
{
    Absolute,
    RelativeToParent,
    Undefined
}

public interface IGUIComponent
{
    string Name { get; set;  }
    GUIComponent Parent { get;  }
    bool IsVisible { get; set; }
    Point LocalPosition { get; }
    Vector2 SizeRelativetoParent { get; }
    Rectangle Rectangle { get;  }
    Sprite Sprite { get; }
    List<GUIComponent> Children { get; }
    void Initialize();
    void Unload();
    void Update(GameTime gameTime);
    void Draw(SpriteBatch spriteBatch);
}

public delegate void OnSelectEventHandler<SelectEventArgs>(GUIComponent sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message { get; init; } = message;
}

public abstract class GUIComponent: IGUIComponent
{
    public string Name { get; set;  }
    /// <summary>
    /// Gets the Parent of the GUIComponent
    /// </summary>
    public GUIComponent Parent { get; private set; }
    /// <summary>
    /// Gets or sets if the GUIComponent is visible
    /// </summary>
    public bool IsVisible { get; set; } = true;
    /// <summary>
    /// Position in pixels relative to the Parent component
    /// </summary>
    public Point LocalPosition { get; protected set;  }
    /// <summary>
    /// Size relative to the parent's size
    /// </summary>
    /// <remarks>1 is 100% of the parent</remarks>
    public Vector2 SizeRelativetoParent { get; protected set; }
    /// <summary>
    /// Gets or sets the AbsoluteSize of the Component in pixels
    /// </summary>
    public Point AbsoluteSize { get; protected set; } = new(ScreenWidth, ScreenHeight);
    private SizeMode _sizeMode;
    /// <summary>
    /// Gets or sets how the component determines its size.
    /// </summary>
    /// <remarks>Absolute or RelativeToParent</remarks>
    public SizeMode SizeMode { get => _sizeMode; set => _sizeMode = ChangeSizeMode(value); }
    /// <summary>
    /// The Rectangle occupied by the GUIComponent
    /// </summary>
    public virtual Rectangle Rectangle  
    {
        get
        {
            Point parentPOS = Parent?.Rectangle.Location ?? Point.Zero;
            if (SizeMode == SizeMode.RelativeToParent)
            {
                Point parentSize = Parent?.Rectangle.Size ?? AbsoluteSize;
                Debug.WriteLine(new Rectangle(parentPOS.X + LocalPosition.X, parentPOS.Y + LocalPosition.Y, (int)(SizeRelativetoParent.X * parentSize.X), (int)(SizeRelativetoParent.Y * parentSize.Y)));
                return new(parentPOS.X + LocalPosition.X, parentPOS.Y + LocalPosition.Y, (int)(SizeRelativetoParent.X * parentSize.X), (int)(SizeRelativetoParent.Y * parentSize.Y));
            }

            else if (SizeMode == SizeMode.Absolute)
            {
                return new(parentPOS.X + LocalPosition.X, parentPOS.Y + LocalPosition.Y, AbsoluteSize.X, AbsoluteSize.Y);
            }
                
            else
                return new();
        } 
    }
    /// <summary>
    /// The Gets or Sets the Sprite that forms the background for the GUIComponent
    /// </summary>
    public Sprite Sprite { get; protected set; }
    /// <summary>
    /// The List of the children of the GUIComponent
    /// </summary>
    public List<GUIComponent> Children { get; } = [];
    private GUIComponent() 
    {
        Sprite = null;
        Parent = null;
        LocalPosition = Point.Zero;
    }
    internal GUIComponent(GUIComponent parent) : base()
    {
        Parent = parent;
        Parent?.AddChild(this);
        OnSelect += SceneManager._inputHandler.SubscribeToSelect;
    }
    /// <summary>
    /// Constructor for a relatively sized Component 
    /// </summary>
    /// <param name="parent">The Parent for this component</param>
    /// <param name="position">The position relative to the parent</param>
    /// <param name="scale">The Scale relative to the parent</param>
    public GUIComponent(GUIComponent parent, Point position, Vector2 scale) : this(parent)
    {
        LocalPosition = position;
        SizeMode = SizeMode.RelativeToParent;
        SizeRelativetoParent = scale;
    }
    /// <summary>
    /// Constructor for absolutely sized Component
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="position"></param>
    /// <param name="dimensions"></param>
    public GUIComponent(GUIComponent parent, Point position, Point dimensions): this(parent)
    {
        LocalPosition = position;
        AbsoluteSize = dimensions;
        SizeMode = SizeMode.Absolute;
    }
    /// <summary>
    /// Adds a given component as a child
    /// </summary>
    /// <param name="child"></param>
    public void AddChild(GUIComponent child)
    {
        child.Parent = this;
        Children.Add(child);
    }
    /// <summary>
    /// Initialize the GUIComponent and all children
    /// </summary>
    public virtual void Initialize()
    {
        foreach(GUIComponent child in Children)
        {
            child.Initialize();
        }
    }
    /// <summary>
    /// Unload the GUIComponent and all children
    /// </summary>
    public virtual void Unload()
    {
        foreach (GUIComponent child in Children)
        {
            child.Unload();
        }
        Children.Clear();
    }
    /// <summary>
    /// Update the Component and all children in reverse order
    /// </summary>
    /// <param name="gameTime"></param>
    public virtual void Update(GameTime gameTime)
    {
        if (!IsVisible) return;
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            Children[i].Update(gameTime);
        }
    }
    /// <summary>
    /// Draws the component and all children using the given SpriteBatch
    /// </summary>
    /// <param name="spriteBatch"></param>
    public virtual void Draw(SpriteBatch spriteBatch)
    {
        if (!IsVisible) return;
        Sprite?.Draw(spriteBatch, Rectangle.Location.ToVector2());
        foreach (GUIComponent child in Children)
        {
            child.Draw(spriteBatch);
        }
    }
    public SizeMode ChangeSizeMode(SizeMode sizeMode)
    {
        if (SizeMode == sizeMode)
        {
            return sizeMode;
        }
        else
        {
            if (sizeMode == SizeMode.RelativeToParent)
            {
                // Take AbsoluteSize and relativize it
                SizeRelativetoParent = (Rectangle.Size / Parent?.Rectangle.Size ?? new(ScreenWidth, ScreenHeight)).ToVector2();
            }
            else if (sizeMode == SizeMode.Absolute)
            {
                // Take RelativeSize and absolutize it

            }
            return sizeMode;
        }
    }
    protected event OnSelectEventHandler<SelectEventArgs> OnSelect;
    protected virtual void Select()
    {
        if (Rectangle.Contains(Core.Input.Mouse.Position) && Core.Input.Mouse.WasButtonJustPressed(MouseButton.Left))
        {
            SelectEventArgs args = new("Hello");
            OnSelect?.Invoke(this, args);
        }
    }
    protected virtual bool Hover()
    {
        if (Rectangle.Contains(Core.Input.Mouse.CurrentState.Position))
            return true;
        else
            return false;
    }
}