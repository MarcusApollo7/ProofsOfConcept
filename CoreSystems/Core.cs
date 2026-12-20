using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheUnbornQueen.CoreSystems.Audio;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.CoreSystems;

public class Core : Game
{
    internal static Core s_instance;

    /// <summary>
    /// Gets a reference to the Core instance.
    /// </summary>
    public static Core Instance => s_instance;

    /// <summary>
    /// Gets the graphics device manager to control the presentation of graphics.
    /// </summary>
    public static GraphicsDeviceManager Graphics { get; private set; }

    /// <summary>
    /// Gets the graphics device used to create graphical resources and perform primitive rendering.
    /// </summary>
    public static new GraphicsDevice GraphicsDevice { get; private set; }

    /// <summary>
    /// Gets the sprite batch used for all 2D rendering.
    /// </summary>
    public static SpriteBatch SpriteBatch { get; private set; }

    /// <summary>
    /// Gets the content manager used to load global assets.
    /// </summary>
    public static new ContentManager Content { get; private set; }

    /// <summary>
    /// Gets a reference to the input management system.
    /// </summary>
    public static InputManager Input { get; private set; }

    /// <summary>
    /// Gets a reference to the audio manager.
    /// </summary>
    public static AudioManager Audio { get; private set; }

    /// <summary>
    /// Gets or Sets a value that indicates if the game should exit when the esc key on the keyboard is pressed.
    /// </summary>
    public static bool ExitOnEscape { get; set; }

    /// <summary>
    /// The width of the screen in pixels
    /// </summary>
    public static int ScreenWidth => GraphicsDevice.Viewport.Width;

    /// <summary>
    /// The height of the screen in pixels
    /// </summary>
    public static int ScreenHeight => GraphicsDevice.Viewport.Height;

    internal static Texture2D WhiteRectangle;
    private static SceneComponent ActiveScene;
    private static SceneComponent NextScene;

    /// <summary>
    /// Creates a new Core instance.
    /// </summary>
    /// <param name="title">The title to display in the title bar of the game window.</param>
    /// <param name="width">The initial width, in pixels, of the game window.</param>
    /// <param name="height">The initial height, in pixels, of the game window.</param>
    /// <param name="fullScreen">Indicates if the game should start in fullscreen mode.</param>
    public Core(string title, int width, int height, bool fullScreen)
    {
        // Ensure that multiple cores are not created.
        if (s_instance != null)
        {
            throw new InvalidOperationException($"Only a single Core instance can be created");
        }

        // Store reference to engine for global member access.
        s_instance = this;

        // Create a new graphics device manager.
        Graphics = new GraphicsDeviceManager(this);

        // Set the graphics defaults.
        Graphics.PreferredBackBufferWidth = width;
        Graphics.PreferredBackBufferHeight = height;
        Graphics.IsFullScreen = fullScreen;

        // Set the window title.
        Window.Title = title;

        // Allow and handle Resizing
        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += new EventHandler<EventArgs>(Window_ClientSizeChanged);

        // Set the core's content manager to a reference of the base Game's
        // content manager.
        Content = base.Content;

        // Set the root directory for content.
        Content.RootDirectory = "Content";

        // Mouse is visible by default.
        IsMouseVisible = true;

        // Exit on Escape is true by default.
        ExitOnEscape = true;
    }

    protected override void Initialize()
    {
        // Set the core's graphics device to a reference of the base Game's
        // graphics device.
        GraphicsDevice = base.GraphicsDevice;

        Audio = new AudioManager();

        base.Initialize();
        // Create the sprite batch instance.
        SpriteBatch = new SpriteBatch(GraphicsDevice);

        // Create a new input manager.
        Input = new InputManager();

        // Create a new audio manager.
        
    }
    protected override void LoadContent()
    {
        WhiteRectangle = new Texture2D(Core.GraphicsDevice, 1, 1);
        WhiteRectangle.SetData([Color.White]);
        Audio.LoadContent(Content);
    }
    protected override void UnloadContent()
    {
        Audio.Dispose();

        base.UnloadContent();
    }
    protected override void Update(GameTime gameTime)
    {
        // Update the input manager.
        Input.Update(gameTime);
        Audio.Update(gameTime);
        if (ExitOnEscape && Input.Keyboard.WasKeyJustPressed(Keys.Escape))
        {
            Exit();
        }
        // if there is a next scene waiting to be switch to, then transition
        // to that scene.
        if (NextScene != null)
        {
            TransitionScene();
        }

        // If there is an active scene, update it.
        ActiveScene?.Update(gameTime);


        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
        // If there is an active scene, draw it.
        ActiveScene?.Draw(gameTime);

        base.Draw(gameTime);
    }

    public static void ChangeScene(SceneComponent next)
    {
        // Only set the next scene value if it is not the same
        // instance as the currently active scene.
        if (ActiveScene != next)
        {
            NextScene = next;
        }
    }

    private static void TransitionScene()
    {
        // If there is an active scene, dispose of it.
        ActiveScene?.Dispose();

        // Force the garbage collector to collect to ensure memory is cleared.
        GC.Collect();

        // Change the currently active scene to the new scene.
        ActiveScene = NextScene;

        // Null out the next scene value so it does not trigger a change over and over.
        NextScene = null;

        // If the active scene now is not null, initialize it.
        // Remember, just like with Game, the Initialize call also calls the
        // Scene.LoadContent
        if (ActiveScene != null)
        {
            ActiveScene.Initialize();
        }
    }
    private void Window_ClientSizeChanged(object sender, EventArgs e)
    {
        Graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
        Graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;
        Graphics.ApplyChanges();
        ActiveScene?.ResizeGUI();
    }
}

