using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TheUnbornQueen.CoreSystems.Graphics.GUI;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public sealed class TextBox : GUIComponent
{
    /// <summary>
    /// Gets or sets the text.
    /// </summary>
    public string Text { get; set; }
    /// <summary>
    /// Gets the font for the text
    /// </summary>
    public SpriteFont Font { get; }
    /// <summary>
    /// Gets the color of the Text
    /// </summary>
    /// <remarks>Default is White</remarks>
    public Color TextColor { get; set; } = Color.White;
    private TextOverflowMode _textOverflowMode;
    private float LineHeight;
    private readonly List<string> _lines = [];
    public TextOverflowMode TextOverflowMode { 
        get => _textOverflowMode;
        set {
            _textOverflowMode = value;
            if (value == TextOverflowMode.Wrap)
            {
                Point TextSize = Font.MeasureString(Text).ToPoint();
                if (TextSize.X <= AbsoluteSize.X && TextSize.Y <= AbsoluteSize.Y)
                {
                    _lines.Add(Text);
                }
                else
                {
                    string[] words = Text.Split(' ');
                    StringBuilder line = new();
                    foreach(string word in words)
                    {
                        if (Font.MeasureString(line + word).X <= AbsoluteSize.X)
                        {
                            if ((_lines.Count + 1) * LineHeight <= AbsoluteSize.Y)
                            {
                                _lines.Add((line + word).ToString());
                            }
                        }
                    }
                }
            }
        }
    }
    public TextBox(GUIComponent parent, Point position, string text, SpriteFont font, int width, int height) : base(parent, position, new Point(width, height))
    {
        IsVisible = true;
        Font = font;
        Text = text;
        LineHeight = Font.MeasureString(Text).Y;
        TextOverflowMode = TextOverflowMode.Wrap;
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
        string text = string.Join("\n", _lines);
        Vector2 textSize = Font.MeasureString(text);
        Vector2 textPosition = (new Vector2(RenderTarget.Width, RenderTarget.Height) - textSize);
        spriteBatch.DrawString(
            Font,
            text,
            textPosition,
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

public enum TextOverflowMode
{
    Wrap,
    AdjustSize
}