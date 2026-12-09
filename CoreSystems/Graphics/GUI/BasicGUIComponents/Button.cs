using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class Button: GUIComponent
{
    private readonly TextBox _text;
    public Action OnButtonAction { get; set; }
    public Button(GUIComponent parent, Point point, string text, SpriteFont spriteFont, int width, int height) : base(parent, point, new Point(width, height))
    {
        _text = new TextBox(this, Point.Zero, text, spriteFont, width, height)
        {
            BackgroundOpacity = 0f,
            TextAlignment = HorizontalAlignment.Center
        };
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (Hover())
        {
            BackgroundColor = Color.Black;
            _text.TextColor = Color.White;
        }
        else
        {
            BackgroundColor = Color.White;
            _text.TextColor = Color.Black;
        }

        if (OnSelect())
            OnClick();
    }
    protected void OnClick()
    {
        OnButtonAction?.Invoke();
    }
}
