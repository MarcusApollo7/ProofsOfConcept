using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class CombatScene(string tileMapXML, float xdim, float ydim): SceneComponent()
{
    Vector2 MapScale = new(xdim, ydim);
    BaseGameMap Map;
    Container DisplayContainer;
    Container PotraitContainer;
    Container DialougeContainer;
    public override void Initialize()
    {
        base.Initialize();
        BackgroundColor = Color.White;
        Map = BaseGameMap.FromFile(Content, tileMapXML, this, MapScale);

        DisplayContainer = new(Color.LightGreen, this, Point.Zero, new Vector2(0.3f, 1f));
        DisplayContainer.MoveToPositionRelativeToParent(.7f, 0f);

        PotraitContainer = new(Color.Black, DisplayContainer, Point.Zero, new Point(300, 375))
        {
            AlignmentToParentX = HorizontalAlignment.Center,
            AlignmentToParentY = VerticalAlignment.Bottom
        };

        DialougeContainer = new(Color.Tan, this, Point.Zero, new Vector2(0.7f, 0.3f))
        {
            AlignmentToParentY = VerticalAlignment.Bottom
        };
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
