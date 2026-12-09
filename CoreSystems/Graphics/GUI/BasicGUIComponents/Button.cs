using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class Button: GUIComponent
{
    TextBox Text;
    public Button(GUIComponent parent, Point point, string text, SpriteFont spriteFont, int width, int height) : base(parent, point, new Point(width, height))
    {
        Text = new TextBox(this, Point.Zero, text, spriteFont, width, height)
        {
            BackgroundColor = Color.White,
            BackgroundOpacity = 0f
        };
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (Hover())
        {
            BackgroundColor = Color.Black;
            Text.TextColor = Color.White;
        }
        else
        {
            BackgroundColor = Color.White;
            Text.TextColor = Color.Black;
        }
    }
}
