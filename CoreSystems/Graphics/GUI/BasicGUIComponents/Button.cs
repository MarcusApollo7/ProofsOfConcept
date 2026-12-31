using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public class Button: GUIComponent
{
    private readonly TextBox _text;
    public Action OnButtonAction { get; set; }
    public Button(int xpos, int ypos, string text, SpriteFont spriteFont, int width, int height) : base(xpos, ypos, width, height)
    {
        _text = new TextBox(0, 0, text, spriteFont, width, height)
        {
            BackgroundOpacity = 0f,
            TextAlignment = HorizontalAlignment.Center
        };
        AddChild(_text);
    }

    public Button(int xpos, int ypos, string text, SpriteFont spriteFont, float width, float height) : base(xpos, ypos, width, height)
    {
        _text = new TextBox(0, 0, text, spriteFont, 1f, 1f)
        {
            BackgroundOpacity = 0f,
            TextAlignment = HorizontalAlignment.Center
        };
        AddChild(_text);
    }

    public void SetBounds(int x, int y, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        SizeMode = SizeMode.Absolute;
        AlignmentToParentX = HorizontalAlignment.Left;
        AlignmentToParentY = VerticalAlignment.Top;
        LocalPosition = new Point(x, y);
        AbsoluteSize = new Point(width, height);
        _text.SetBounds(0, 0, width, height);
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
