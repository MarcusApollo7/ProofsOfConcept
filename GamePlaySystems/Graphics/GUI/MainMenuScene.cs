using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

internal class MainMenuScene() : SceneComponent()
{
    SpriteFont DisplayFont;
    const string TitleText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";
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

        Point titleSize = DisplayFont.MeasureString(TitleText).ToPoint();
        int titleWidth = Math.Min(titleSize.X, Core.ScreenWidth);
        TitleBox = new(this, Point.Zero, TitleText, DisplayFont, (int)(Core.ScreenWidth * .4f), titleSize.Y * 2)
        {
            TextAlignment = HorizontalAlignment.Center,
            AlignmentToParentX = HorizontalAlignment.Center
        };
        TitleBox.MoveToPositionRelativeToParent(.5f, 0.25f);
        // Create Buttons
        // Create Button to enter combat
        Point CombatButtonSize = DisplayFont.MeasureString(CombatButtonText).ToPoint();
        CombatButton = new(this, Point.Zero, CombatButtonText, DisplayFont, CombatButtonSize.X, CombatButtonSize.Y)
        {
            AlignmentToParentX = HorizontalAlignment.Center,
            AlignmentToParentY = VerticalAlignment.Center
        };
        CombatButton.MoveToPositionRelativeToParent(.25f, .75f);
        CombatButton.OnButtonAction = () => Core.ChangeScene(new CombatScene("tilemap-walk-definition.xml", TheUnbornQueen.MapScale.X, TheUnbornQueen.MapScale.Y));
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
