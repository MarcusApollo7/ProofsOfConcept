using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;


public enum SizeMode
{
    Absolute,
    RelativeToParent,
    Undefined
}

public interface IGUIComponent
{
    GraphicsDevice GraphicsDevice { get; set; }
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
    void OnSelect();
    RenderTarget2D Draw(SpriteBatch spriteBatch);
}

public delegate void OnSelectEventHandler<SelectEventArgs>(GUIComponent sender, SelectEventArgs e);
public class SelectEventArgs(string message) : EventArgs
{
    public string Message { get; init; } = message;
}

public abstract class GUIComponent: IGUIComponent
{
    /// <summary>
    /// Gets the Parent Component of this component
    /// </summary>
    public GUIComponent Parent { get; private set; }
    /// <summary>
    /// Gets or sets the GraphicsDevice used to render this component
    /// </summary>
    public GraphicsDevice GraphicsDevice { get; set; }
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
    public Point AbsoluteSize { get; protected set; }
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
            Point originOffset = Origin.ToPoint();
            Point componentPosition = new(
                parentPOS.X + LocalPosition.X - originOffset.X,
                parentPOS.Y + LocalPosition.Y - originOffset.Y);
            if (SizeMode == SizeMode.RelativeToParent)
            {
                Point parentSize = Parent?.Rectangle.Size ?? new Point(1, 1);
                return new(componentPosition.X, componentPosition.Y, (int)(SizeRelativetoParent.X * parentSize.X), (int)(SizeRelativetoParent.Y * parentSize.Y));
            }

            else if (SizeMode == SizeMode.Absolute)
            {
                return new(componentPosition.X, componentPosition.Y, AbsoluteSize.X, AbsoluteSize.Y);
            }
                
            else
                return new();
        } 
    }
    /// <summary>
    /// The Gets or Sets the Sprite that forms the background for the GUIComponent
    /// </summary>
    private Sprite _sprite;
    public Sprite Sprite
    {
        get => _sprite;
        protected set
        {
            _sprite = value;
            if (_sprite != null)
            {
                _sprite.Origin = _componentOrigin;
            }
        }
    }
    private Vector2 _componentOrigin;
    public Vector2 Origin
    {
        get => _componentOrigin;
        set
        {
            _componentOrigin = value;
            if (Sprite != null)
            {
                Sprite.Origin = value;
            }
        }
    }
    /// <summary>
    /// The List of the children of the GUIComponent
    /// </summary>
    public List<GUIComponent> Children { get; } = [];
    /// <summary>
    /// Gets or sets the background color.
    /// </summary>
    public Color BackgroundColor { get; set; } = Color.Black;
    /// <summary>
    /// Gets or sets the BackgroundOpacity
    /// </summary>
    /// <remarks>1 is totally opaque and 0 is totally transparent</remarks>
    public float BackgroundOpacity { get; set; } = 1f;
    protected RenderTarget2D RenderTarget;
    private GUIComponent() 
    {
        GraphicsDevice = Core.GraphicsDevice;
        Sprite = null;
        Parent = null;
        LocalPosition = Point.Zero;
        AbsoluteSize = new Point(1, 1);
        CenterOrigin();
        RenderTarget = new RenderTarget2D(
            Core.GraphicsDevice,
            Rectangle.Width,
            Rectangle.Height,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.PreserveContents);
        BackgroundOpacity = 1f;
    }
    internal GUIComponent(GUIComponent parent) : this()
    {
        Parent = parent;
        Parent?.AddChild(this);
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
        SizeRelativetoParent = scale;
        SizeMode = SizeMode.RelativeToParent;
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
        
        foreach (GUIComponent child in Children)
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
    public virtual RenderTarget2D Draw(SpriteBatch spriteBatch)
    {
        if (!IsVisible) return null;

        EnsureRenderTarget();

        RenderTargetBinding[] previousTargets = GraphicsDevice.GetRenderTargets();
        RenderTarget2D previousTarget = previousTargets.Length > 0
            ? previousTargets[0].RenderTarget as RenderTarget2D
            : null;

        GraphicsDevice.SetRenderTarget(RenderTarget);
        GraphicsDevice.Clear(Color.Transparent);

        spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        if (Sprite != null)
        {
            Sprite.LayerDepth = 0;
            Sprite.Draw(spriteBatch, Vector2.Zero);
        }

        spriteBatch.Draw(
            Core.WhiteRectangle,
            new Rectangle(Point.Zero, new Point(RenderTarget.Width, RenderTarget.Height)),
            null,
            BackgroundColor * BackgroundOpacity,
            0f,
            Vector2.Zero,
            SpriteEffects.None,
            0.1f);
        spriteBatch.End();

        foreach (GUIComponent child in Children)
        {
            RenderTarget2D childTarget = child.Draw(spriteBatch);
            if (childTarget == null) continue;

            GraphicsDevice.SetRenderTarget(RenderTarget);
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
            spriteBatch.Draw(
                childTarget,
                new Rectangle(child.LocalPosition, new Point(childTarget.Width, childTarget.Height)),
                null,
                Color.White,
                0f,
                child.Origin,
                SpriteEffects.None,
                0.05f);
            spriteBatch.End();
        }

        GraphicsDevice.SetRenderTarget(previousTarget);
        return RenderTarget;
    }
    public void OnSelect()
    {
        foreach(GUIComponent child in Children)
        {
            child.OnSelect();
        }
    }
    private void CenterOrigin()
    {
        Origin = new Vector2(Rectangle.Width / 2f, Rectangle.Height / 2f);
    }
    public void MoveToPositionRelativeToParent(float xPos, float yPos)
    {
        CenterOrigin();
        LocalPosition = (Parent.Rectangle.Size.ToVector2() * new Vector2(xPos, yPos)).ToPoint();
    }
    private void EnsureRenderTarget()
    {
        int width = Math.Max(1, Rectangle.Width);
        int height = Math.Max(1, Rectangle.Height);

        if (RenderTarget != null && RenderTarget.Width == width && RenderTarget.Height == height)
            return;

        RenderTarget?.Dispose();
        RenderTarget = new RenderTarget2D(
            GraphicsDevice,
            width,
            height,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.PreserveContents);
    }
    private SizeMode ChangeSizeMode(SizeMode sizeMode)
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
                SizeRelativetoParent = (Rectangle.Size / Parent?.Rectangle.Size ?? new(Core.ScreenWidth, Core.ScreenHeight)).ToVector2();
            }
            else if (sizeMode == SizeMode.Absolute)
            {
                // Take RelativeSize and absolutize it

            }
            return sizeMode;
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