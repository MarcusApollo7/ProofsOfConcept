using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;


public enum SizeMode
{
    Absolute,
    RelativeToParent,
    Undefined
}

public enum HorizontalAlignment
{
    Left,
    Center,
    Right
}
public enum VerticalAlignment
{
    Top,
    Center,
    Bottom
}

public interface IGUIComponent
{
    GraphicsDevice GraphicsDevice { get; set; }
    GUIComponent Parent { get;  }
    bool IsVisible { get; set; }
    Point LocalPosition { get; }
    Vector2 SizeRelativetoParent { get; }
    Rectangle Rectangle { get;  }
    List<GUIComponent> Children { get; }
    void Initialize();
    void Unload();
    void Update(GameTime gameTime);
    RenderTarget2D Draw(SpriteBatch spriteBatch);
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
    /// Gets or sets the content manager.
    /// </summary>
    public virtual ContentManager Content { get; set; }
    /// <summary>
    /// Gets or sets the TextureAtlas used by the sprite
    /// </summary>
    public TextureAtlas Atlas { get; set; }
    /// <summary>
    /// Gets or sets if the GUIComponent is visible
    /// </summary>
    public bool IsVisible { get; set; } = true;
    /// <summary>
    /// Position in pixels relative to the center of the parent component
    /// </summary>
    public Point LocalPosition { get; protected set;  }
    private Vector2? _positionRelativeToParent;
    /// <summary>
    /// Gets or sets the Alignment in the x direction
    /// </summary>
    public HorizontalAlignment AlignmentToParentX { get; set; } = HorizontalAlignment.Left;
    /// <summary>
    /// Gets or sets the Alignment in the y direction
    /// </summary>
    public VerticalAlignment AlignmentToParentY { get; set; } = VerticalAlignment.Top;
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
            Point parentLocation = Parent?.Rectangle.Location ?? Point.Zero;
            Point parentSize = Parent?.Rectangle.Size ?? Point.Zero;

            int width = SizeMode switch
            {
                SizeMode.Absolute => AbsoluteSize.X,
                SizeMode.RelativeToParent => (int)(SizeRelativetoParent.X * parentSize.X),
                _ => 0
            };

            int height = SizeMode switch
            {
                SizeMode.Absolute => AbsoluteSize.Y,
                SizeMode.RelativeToParent => (int)(SizeRelativetoParent.Y * parentSize.Y),
                _ => 0
            };

            int x = AlignmentToParentX switch
            {
                HorizontalAlignment.Left => 0,
                HorizontalAlignment.Center => (parentSize.X - width) / 2,
                HorizontalAlignment.Right => parentSize.X - width,
                _ => 0
            };

            int y = AlignmentToParentY switch
            {
                VerticalAlignment.Top => 0,
                VerticalAlignment.Center => (parentSize.Y - height) / 2,
                VerticalAlignment.Bottom => parentSize.Y - height,
                _ => 0
            };

            return new(
                parentLocation.X + x + LocalPosition.X,
                parentLocation.Y + y + LocalPosition.Y,
                width,
                height);
        }
    }
    /// <summary>
    /// The Gets or Sets the Sprite that forms the background for the GUIComponent
    /// </summary>
    private Sprite Sprite { get; set; }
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
    /// <summary>
    /// The RenderTarget for the component
    /// </summary>
    protected RenderTarget2D RenderTarget;
    private DepthFormat _renderTargetDepthFormat;
    protected virtual DepthFormat RenderTargetDepthFormat => DepthFormat.None;
    /// <summary>
    /// Default GUIComponent Constructor
    /// </summary>
    public GUIComponent() 
    {
        LocalPosition = Point.Zero;
        AbsoluteSize = new Point(1, 1);
        BackgroundOpacity = 1f;
    }
    /// <summary>
    /// Constructor for a relatively sized Component 
    /// </summary>
    /// <param name="position">The position relative to the parent</param>
    /// <param name="scale">The Scale relative to the parent</param>
    public GUIComponent(int xpos, int ypos, float xscale, float yscale) : this()
    {
        LocalPosition = new(xpos, ypos);
        SizeMode = SizeMode.RelativeToParent;
        SizeRelativetoParent = new(xscale, yscale);
    }
    /// <summary>
    /// Constructor for absolutely sized Component
    /// </summary>
    /// <param name="position"></param>
    /// <param name="dimensions"></param>
    public GUIComponent(int xpos, int ypos, int xdim, int ydim) : this()
    {
        LocalPosition = new(xpos, ypos);
        SizeMode = SizeMode.Absolute;
        AbsoluteSize = new(xdim, ydim);
    }
    /// <summary>
    /// Adds a given component as a child
    /// </summary>
    /// <param name="child"></param>
    public void AddChild(GUIComponent child)
    {
        child.Parent = this;
        Children.Add(child);
        child.Content = Content;
    }
    /// <summary>
    /// Initialize the GUIComponent and all children
    /// </summary>
    public virtual void Initialize()
    {
        GraphicsDevice = Core.GraphicsDevice;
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
        RenderTarget?.Dispose();
        RenderTarget = null;

        foreach (GUIComponent child in Children)
        {
            child.Unload();
        }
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
    /// Renders the component background, its custom content, and its children to its render target.
    /// </summary>
    /// <param name="spriteBatch">The sprite batch used for rendering.</param>
    public virtual RenderTarget2D Draw(SpriteBatch spriteBatch)
    {
        if (!IsVisible) return null;

        EnsureRenderTarget();

        RenderTargetBinding[] previousTargets = GraphicsDevice.GetRenderTargets();
        RenderTarget2D previousTarget = previousTargets.Length > 0
            ? previousTargets[0].RenderTarget as RenderTarget2D
            : null;

        // Render the component's background and content before compositing its children.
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

        DrawContent(spriteBatch);

        foreach (GUIComponent child in Children)
        {
            RenderTarget2D childTarget = child.Draw(spriteBatch);
            if (childTarget == null) continue;

            GraphicsDevice.SetRenderTarget(RenderTarget);
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
            // LocalPosition offsets the child center from this component's center.
            Point childTopLeft = child.Rectangle.Location - Rectangle.Location;
            spriteBatch.Draw(
                childTarget,
                new Rectangle(childTopLeft, new Point(childTarget.Width, childTarget.Height)),
                null,
                Color.White,
                0f,
                Vector2.Zero,
                SpriteEffects.None,
                0.05f);
            spriteBatch.End();
        }

        GraphicsDevice.SetRenderTarget(previousTarget);
        return RenderTarget;
    }
    /// <summary>
    /// Draws component-specific content after the background and before child components.
    /// The component's render target is active when this method is called.
    /// </summary>
    /// <param name="spriteBatch">The sprite batch used for rendering.</param>
    protected virtual void DrawContent(SpriteBatch spriteBatch)
    {

    }
    public bool OnSelect()
    {
        if (Hover() && Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
            return true;
        else
            return false;
    }
    /// <summary>
    /// Moves the Component to relative to its parent
    /// </summary>
    /// <param name="xPos">The x position the AlignmentAnchor is place relative to the parent</param>
    /// <param name="yPos">The y position the AlignmentAnchor is place relative to the parent</param>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void MoveToPositionRelativeToParent(float xPos, float yPos)
    {
        if (Parent == null)
        {
            throw new InvalidOperationException("The component must have a parent.");
        }

        _positionRelativeToParent = new(xPos, yPos);
        UpdatePositionFromRelativeCoordinates();
    }
    private void UpdatePositionFromRelativeCoordinates()
    {
        if (_positionRelativeToParent is not Vector2 relativePosition || Parent == null)
        {
            return;
        }

        Point parentSize = Parent.Rectangle.Size;
        float anchorX = AlignmentToParentX switch
        {
            HorizontalAlignment.Left => 0f,
            HorizontalAlignment.Center => 0.5f,
            HorizontalAlignment.Right => 1f,
            _ => throw new ArgumentOutOfRangeException()
        };

        float anchorY = AlignmentToParentY switch
        {
            VerticalAlignment.Top => 0f,
            VerticalAlignment.Center => 0.5f,
            VerticalAlignment.Bottom => 1f,
            _ => throw new ArgumentOutOfRangeException()
        };

        LocalPosition = new(
            (int)MathF.Round((relativePosition.X - anchorX) * parentSize.X),
            (int)MathF.Round((relativePosition.Y - anchorY) * parentSize.Y));
    }
    private void EnsureRenderTarget()
    {
        GraphicsDevice ??= Core.GraphicsDevice; 
        int width = Math.Max(1, Rectangle.Width);
        int height = Math.Max(1, Rectangle.Height);
        DepthFormat depthFormat = RenderTargetDepthFormat;

        if (RenderTarget != null &&
            RenderTarget.Width == width &&
            RenderTarget.Height == height &&
            _renderTargetDepthFormat == depthFormat)
        {
            return;
        }

        RenderTarget?.Dispose();
        RenderTarget = new RenderTarget2D(
            GraphicsDevice,
            width,
            height,
            false,
            SurfaceFormat.Color,
            depthFormat,
            0,
            RenderTargetUsage.PreserveContents);
        _renderTargetDepthFormat = depthFormat;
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
    protected bool Hover()
    {
        if (Rectangle.Contains(Core.Input.Mouse.CurrentState.Position))
            return true;
        else
            return false;
    }
    public virtual void ResizeGUI()
    {
        UpdatePositionFromRelativeCoordinates();
        foreach (GUIComponent child in Children)
        {
            child.ResizeGUI();
        }
    }
    public void AddSprite(string spriteName)
    {
        Sprite = Atlas?.CreateSprite(spriteName);
    }
}
