using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems.Graphics;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems.Graphics.ScreenElements;

public class TextBox: ScreenElement
{
    private SpriteFont Font {get; set; }
    private Color TextColor {get; set; } = Color.Black;
    private Color BackgroundColor {get; set; } = Color.White;
    private int BoxWidth {get; }
    private int BoxHeight {get; }
    public override Rectangle SpriteRectangle => new((int)ScreenPosition.X, (int)ScreenPosition.Y, BoxWidth, BoxHeight);
    public TextBox(Vector2 position, string text, SpriteFont font, int width, int height): base(position, text)
    {
        Font = font;
        BoxWidth = width;
        BoxHeight = height;
    }
    public override void Hover()
    {
        if (SpriteRectangle.Contains(TheUnbornQueen.Input.Mouse.Position))
        {
            TextColor = Color.White;
            BackgroundColor = Color.Black;
        }
        else
        {
            TextColor = Color.Black;
            BackgroundColor = Color.White;
        }
    }
}