using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Gum;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using POCLibrary;
using POCLibrary.Combat;
using POCLibrary.Combat.Graphics;
using POCLibrary.Combat.Graphics.Basics;
using POCLibrary.Combat.Logic;
using POCLibrary.Combat.Managers;
using POCLibrary.Economics;
using POCLibrary.Economics.EconMap;
using POCLibrary.Economics.Market;
using POCLibrary.SpaceMap;
using UnbornQueen.Screens;


namespace UnbornQueen;

public class UnbornQueenGame : Core
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;
    internal const float MapScreenFraction = 0.7f;
    private const int MapTileSize = 20;
    internal const int MapColumns = 16;
    internal const int MapRows = 9;
    private const float ZoomSpeed = 1f;
    internal SpriteFont Font {get; set; }
    private CombatManager _combatManager = new();
    private EconManager _econManager;
    private StellarMap _stellarMap;
    private GumService GumUI => GumService.Default;

    public UnbornQueenGame() : base("The Unborn Queen", ScreenWidth, ScreenHeight, false)
    {
        Helper.Scale = GetMapScale(ScreenWidth, ScreenHeight);
        _combatManager.Map?.SetScale(Helper.Scale);
        foreach (ScreenElement element in _combatManager._currentState.ScreenElements)
        {
            element.Sprite.Scale = Helper.Scale;
            if (element is PhantomElement phantomElement)
            {
                phantomElement.ResetScreenPosition();
            }
            if (element is CombatElement combatElement)
            {
                combatElement.ResetScreenPosition();
            }
        } 
    }
    private static Vector2 GetMapScale(int screenWidth, int screenHeight)
    {
        return new(
            screenWidth * MapScreenFraction / (MapTileSize * MapColumns),
            screenHeight * MapScreenFraction / (MapTileSize * MapRows));
    }

    protected override void Initialize()
    {
        // Init Base Class
        base.Initialize();
        var gumProject = GumUI.Initialize(this, "GumUI/GumProject.gumx");
        GumService.Default.EnableZoomToWindow();
        
        var screen = new MainScreen();
        screen.AddToRoot();
        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += new EventHandler<EventArgs>(Window_ClientSizeChanged);
    }
    protected override void LoadContent()
    {
        Font = Content.Load<SpriteFont>("Fonts/font");
        Texture2D IsoTexture = Content.Load<Texture2D>("Images/BasicTileColor");
         _stellarMap = new(10, 5, 5, IsoTexture);
        _econManager = new();
        // Init combatManger
        // _combatManager.Initialize(Graphics.GraphicsDevice);
        // _combatManager.LoadContent("images/atlas-definition.xml");
        _econManager.LoadContent();
    }
    protected override void Update(GameTime gameTime)
    {
        // TODO: Add your update logic here
        base.Update(gameTime);
        if (Input.Mouse.ScrollWheelDelta != 0)
        {
            Helper.Scale += new Vector2(Input.Mouse.ScrollWheelDelta * ZoomSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds, Input.Mouse.ScrollWheelDelta * ZoomSpeed *  (float)gameTime.ElapsedGameTime.TotalSeconds);
        } 
        // _combatManager.Update(gameTime);
        GumUI.Update(gameTime);
        _stellarMap.Update(gameTime);
        _econManager.Update(gameTime);
        if (Input.Mouse.WasButtonJustPressed(POCLibrary.Input.MouseButton.Left))
        {
            Debug.Write(_econManager.ToString());
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
        GraphicsDevice.Clear(Color.Black);
        
        
        GumUI.Draw();
        // Begin the sprite batch to prepare for rendering.
        SpriteBatch.Begin(SpriteSortMode.FrontToBack, samplerState: SamplerState.PointClamp);
        _stellarMap.Draw(SpriteBatch);
        // _combatManager.Draw(SpriteBatch);

        // Always end the sprite batch when finished.
        SpriteBatch.End();
    }   
    private void Window_ClientSizeChanged(object sender, EventArgs e)
    {
        // Update backbuffer or layout here
        Graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
        Graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;
        Graphics.ApplyChanges();
        Helper.Scale = GetMapScale(Window.ClientBounds.Width, Window.ClientBounds.Height);
        // _combatManager.Map?.SetScale(Helper.Scale);
        // foreach (ScreenElement element in _combatManager._currentState.ScreenElements)
        // {
        //     element.Sprite.Scale = Helper.Scale;
        //     if (element is BaseCombatant combatant)
        //     {
        //         combatant.Phantom.Sprite.Scale = Helper.Scale;
        //         combatant.Phantom.ResetScreenPosition();
        //         combatant.ResetScreenPosition();
        //     }
        //     else if (element is CombatElement combatElement)
        //     {
        //         combatElement.ResetScreenPosition();
        //     }
        // }
    }
}


