# nullable enable

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public class SceneComponent: GUIComponent, IDisposable
{
    public sealed class SelectionManager
    {
        public ISelectable? SelectedItem { get; private set; }
        public event Action<SelectionData?>? SelectionChanged;
        public void Select(ISelectable? item)
        {
            if (ReferenceEquals(SelectedItem, item))
                return;

            SelectedItem = item;

            SelectionChanged?.Invoke(
                item?.GetSelectionData());
        }

        public void Clear()
        {
            Select(null);
        }

        public void UpdateSelectedItem()
        {
            if (Core.Input.WasActionJustPressed(
                InputAction.SecondaryClick))
            {
                Clear();
            }
        }
    }
    public SelectionManager Selection { get; } = new();
    
    /// <summary>
    /// Gets the ContentManager used for loading scene-specific assets.
    /// </summary>
    /// <remarks>
    /// Assets loaded through this ContentManager will be automatically unloaded when this scene ends.
    /// </remarks>
    public override ContentManager Content { get; set; }
    
    /// <summary>
    /// Gets or Sets the spritefont used for rendering the heading text in this scene
    /// </summary>
    public SpriteFont? HeadingFont { get; set; }
    /// <summary>
    /// Gets or sets the font used to render label text.
    /// </summary>
    public SpriteFont? LabelFont { get; set; }
    /// <summary>
    /// Gets or sets the font used to render button text.
    /// </summary>
    public SpriteFont? ButtonFont { get; set; }
    /// <summary>
    /// Gets or sets the font used for body text.
    /// </summary>
    public SpriteFont? BodyFont { get; set; }
    /// <summary>
    /// Gets a value that indicates if the scene has been disposed of.
    /// </summary>
    public bool IsDisposed { get; private set; }

    /// <summary>
    /// Rectangle for the Scene which is the screen size.
    /// </summary>
    public override Rectangle Rectangle
    {
        get
        {
            return new(0, 0, AbsoluteSize.X, AbsoluteSize.Y);
        }
    }

    public SceneComponent() : base(0, 0, Core.ScreenWidth, Core.ScreenHeight)
    {
        // Create a content manager for the scene
        Content = new ContentManager(Core.Content.ServiceProvider)
        {
            // Set the root directory for content to the same as the root directory
            // for the game's content.
            RootDirectory = Core.Content.RootDirectory
        };
        SizeMode = SizeMode.Absolute;
        AbsoluteSize = new(Core.ScreenWidth, Core.ScreenHeight);
        IsVisible = true;
    }

    // Finalizer, called when object is cleaned up by garbage collector.
    ~SceneComponent() => Dispose(false);

    /// <summary>
    /// Initializes the scene.
    /// </summary>
    /// <remarks>
    /// When overriding this in a derived class, ensure that base.Initialize()
    /// still called as this is when LoadContent is called.
    /// </remarks>
    public override void Initialize()
    {
        LoadContent();
        foreach(GUIComponent child in Children)
        {
            child.Initialize();
        }
    }
    /// <summary>
    /// Override to provide logic to load content for the scene.
    /// </summary>
    public virtual void LoadContent() => LoadFonts();

    protected void LoadFonts()
    {
        HeadingFont = Content.Load<SpriteFont>("Fonts/Heading");
        BodyFont = Content.Load<SpriteFont>("Fonts/Body");
        LabelFont = Content.Load<SpriteFont>("Fonts/Label");
        ButtonFont = Content.Load<SpriteFont>("Fonts/Button");
    }

    /// <summary>
    /// Unloads scene-specific content.
    /// </summary>
    public override void Unload()
    {
        base.Unload();
        Content?.Unload();
    }
    /// <summary>
    /// Updates this scene.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current frame.</param>
    public override void Update(GameTime gameTime) 
    {
        base.Update(gameTime);
    }

    /// <summary>
    /// Draws this scene.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current frame.</param>
    /// <remarks>Do not use Draw(SpriteBatch) from GUIComponent for consistences sake</remarks>
    public virtual void Draw(GameTime gameTime) { }
    /// <summary>
    /// Disposes of this scene.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes of this scene.
    /// </summary>
    /// <param name="disposing">'
    /// Indicates whether managed resources should be disposed.  This value is only true when called from the main
    /// Dispose method.  When called from the finalizer, this will be false.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        if (IsDisposed)
        {
            return;
        }

        if (disposing)
        {
            Unload();
            Content?.Dispose();
        }
        IsDisposed = true;
    }
    public override void ResizeGUI()
    {
        AbsoluteSize = new(Core.ScreenWidth, Core.ScreenHeight);
        base.ResizeGUI();
    }
    protected virtual void UpdateSelection(SelectionData data)
    {

    }
}

