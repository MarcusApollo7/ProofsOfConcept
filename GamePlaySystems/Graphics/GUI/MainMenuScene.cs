using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

internal class MainMenuScene(int ScreenWidth, int ScreenHeight) : SceneComponent(ScreenWidth, ScreenHeight)
{
    SpriteFont DisplayFont;
    const string TitleText = "THE UNBORN QUEEN";
    TextBox TitleBox;
    const string CombatButtonText = "I AM A BUTTON";
    Button CombatButton;
    public override void Initialize()
    {
        base.Initialize();
    }
    public override void LoadContent()
    {
        // Set Background Color to a dark blue
        BackgroundColor = new Color(32, 40, 78, 255);

        // Load Font
        DisplayFont = Content.Load<SpriteFont>("Fonts/Roboto-Regular");

        // Create Title TextBox
        Point titleSize = DisplayFont.MeasureString(TitleText).ToPoint();
        TitleBox = new(this, Point.Zero, TitleText, DisplayFont, titleSize.X, titleSize.Y);
        TitleBox.MoveToPositionRelativeToParent(0.5f, 0.25f);
        TitleBox.BackgroundOpacity = 0f;
        // Create Buttons
        // Create Button to enter combat
        Point CombatButtonSize = DisplayFont.MeasureString(CombatButtonText).ToPoint();
        CombatButton = new(this, Point.Zero, CombatButtonText, DisplayFont, CombatButtonSize.X, CombatButtonSize.Y);
        CombatButton.MoveToPositionRelativeToParent(.25f, .75f);
        Debug.WriteLine(CombatButton.Rectangle.Center);
    }
    public override void Draw(GameTime gameTime)
    {
        RenderTarget2D sceneTarget = base.Draw(Core.SpriteBatch);

        Core.GraphicsDevice.SetRenderTarget(null);
        Core.GraphicsDevice.Clear(BackgroundColor);
        Core.SpriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        Core.SpriteBatch.Draw(sceneTarget, Rectangle, Color.White);
        Core.SpriteBatch.End();
    }
    public override void Update(GameTime gameTime)
    {
        foreach(GUIComponent child in Children)
        {
            child.Update(gameTime);
        }
    }
}
