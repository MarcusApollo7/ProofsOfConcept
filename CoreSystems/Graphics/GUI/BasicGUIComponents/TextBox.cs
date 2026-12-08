using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class TextBox : GUIComponent
{
    private string Text;
    private SpriteFont Font { get; set; }
    private Color TextColor { get; set; } = Color.White;
    public TextBox(GUIComponent parent, Point position, string text, SpriteFont font, int width, int height) : base(parent, position, new Point(width, height))
    {
        IsVisible = true;
        Font = font;
        Text = text;
    }
    public override RenderTarget2D Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);

        RenderTargetBinding[] previousTargets = GraphicsDevice.GetRenderTargets();
        RenderTarget2D previousTarget = previousTargets.Length > 0
            ? previousTargets[0].RenderTarget as RenderTarget2D
            : null;

        GraphicsDevice.SetRenderTarget(RenderTarget);
        spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        spriteBatch.DrawString(
            Font,
            Text,
            Vector2.Zero,
            TextColor,
            0f,
            Vector2.Zero,
            Vector2.One,
            SpriteEffects.None,
            0.2f);
        spriteBatch.End();

        GraphicsDevice.SetRenderTarget(previousTarget);
        return RenderTarget;
    }
}

