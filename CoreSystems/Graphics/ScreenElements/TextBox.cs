using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.CoreSystems.Graphics.ScreenElements;

public class TextBox : GUIComponent
{
    private readonly string Text;
    private SpriteFont Font { get; set; }
    private Color TextColor { get; set; } = Color.Black;
    private Color BackgroundColor { get; set; } = Color.White;
    public TextBox(Vector2 position, string text, SpriteFont font, int width, int height)
    {
        Font = font;
        Text = text;
        
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(Font, Text, Rectangle.Location.ToVector2(), TextColor);
    }
}

