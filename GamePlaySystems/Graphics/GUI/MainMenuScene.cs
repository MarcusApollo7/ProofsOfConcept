using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

internal class MainMenuScene(int ScreenWidth, int ScreenHeight) : SceneComponent(ScreenWidth, ScreenHeight)
{
    SpriteFont DisplayFont;
    const string TitleText = "THIS IS A TITLE";
    TextBox TitleBox;
    public override void Initialize()
    {
        base.Initialize();
    }
    public override void LoadContent()
    {
        BackgroundColor = new Color(32, 40, 78, 255);
        DisplayFont = Content.Load<SpriteFont>("Fonts/Roboto-Regular");
        Point titleSize = DisplayFont.MeasureString(TitleText).ToPoint();
        Point titlePosition = new(
            (Core.ScreenWidth - titleSize.X) / 2,
            (Core.ScreenHeight - titleSize.Y) / 2);
        TitleBox = new(this, titlePosition, TitleText, DisplayFont, 100, 100);
        TitleBox.BackgroundOpacity = 0f;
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
}
