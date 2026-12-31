using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public sealed class TextBox : GUIComponent
{
    private string _text;
    /// <summary>
    /// Gets or sets the text.
    /// </summary>
    public string Text { get => _text; set 
        {
            _text = value;
            RenderTextLines();
        } 
    }
    /// <summary>
    /// Gets the font for the text
    /// </summary>
    public SpriteFont Font { get; }
    /// <summary>
    /// Gets the color of the Text
    /// </summary>
    /// <remarks>Default is White</remarks>
    public Color TextColor { get; set; } = Color.White;
    /// <summary>
    /// Gets or sets the horizontal alignment of the text within this box.
    /// </summary>
    public HorizontalAlignment TextAlignment { get; set; } = HorizontalAlignment.Left;
    private int _scrollOffset;
    private TextOverflowMode _textOverflowMode;
    private readonly List<string> _lines = [];
    public TextOverflowMode TextOverflowMode { 
        get => _textOverflowMode;
        set {
            _textOverflowMode = value;
            if (value == TextOverflowMode.Wrap)
                RenderTextLines();
        }
    }
    public TextBox(int xpos, int ypos, string text, SpriteFont font, int width, int height) : base(xpos, ypos, width, height)
    {
        IsVisible = true;
        Font = font;
        Text = text;
        TextOverflowMode = TextOverflowMode.Wrap;
    }

    public TextBox(int xpos, int ypos, string text, SpriteFont font, float width, float height) : base(xpos, ypos, width, height)
    {
        IsVisible = true;
        Font = font;
        Text = text;
        TextOverflowMode = TextOverflowMode.Wrap;
    }

    public override void Initialize()
    {
        base.Initialize();
        RenderTextLines();
    }

    public override void ResizeGUI()
    {
        base.ResizeGUI();
        RenderTextLines();
        _scrollOffset = ClampScrollOffset(_scrollOffset);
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
        RenderTextLines();
        _scrollOffset = ClampScrollOffset(_scrollOffset);
    }
    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        float textHeight = _lines.Count * Font.LineSpacing;
        float y = Math.Max(0f, (RenderTarget.Height - textHeight) / 2f);
        _scrollOffset = ClampScrollOffset(_scrollOffset);

        spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        for (int lineNum = 0; lineNum < _lines.Count; lineNum++)
        {
            Vector2 lineSize = Font.MeasureString(_lines[lineNum]);
            (float x, Vector2 origin) = TextAlignment switch
            {
                HorizontalAlignment.Center => (RenderTarget.Width / 2f, new Vector2(lineSize.X / 2f, 0f)),
                HorizontalAlignment.Right => (RenderTarget.Width, new Vector2(lineSize.X, 0f)),
                _ => (0f, Vector2.Zero)
            };

            Vector2 linePosition = new(x, y + _scrollOffset * Font.LineSpacing);
            if (RenderTarget.Height > linePosition.Y && linePosition.Y >= 0)
                spriteBatch.DrawString(Font, _lines[lineNum], linePosition, TextColor, 0f, origin, Vector2.One, SpriteEffects.None, 0.2f);
            y += Font.LineSpacing;
        }
        spriteBatch.End();
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (Hover())
        {
            _scrollOffset = ClampScrollOffset(
                _scrollOffset + Core.Input.Mouse.ScrollWheelDelta / Font.LineSpacing);
        }
    }
    private int ClampScrollOffset(int scrollOffset)
    {
        int contentHeight = _lines.Count * Font.LineSpacing;
        int viewportHeight = Math.Max(1, Rectangle.Height);
        int maxScrollLines = Math.Max(
            0,
            (int)Math.Ceiling((contentHeight - (double)viewportHeight) / Font.LineSpacing));

        return Math.Clamp(scrollOffset, -maxScrollLines, 0);
    }
    private void RenderTextLines()
    {
        _lines.Clear();
        foreach (string paragraph in Text.Split('\n'))
            {
                StringBuilder line = new();
                foreach (string word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    string candidate = line.Length == 0 ? word : $"{line} {word}";
                    if (line.Length > 0 && Font.MeasureString(candidate).X > Rectangle.Width)
                    {
                        _lines.Add(line.ToString());
                        line.Clear();
                        line.Append(word);
                    }
                    else
                    {
                        line.Clear();
                        line.Append(candidate);
                    }
                }
                if (line.Length > 0)
                {
                    _lines.Add(line.ToString());
                }
            }
        }
}

public enum TextOverflowMode
{
    Wrap
}


