using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;

public sealed class ScrollableTable : GUIComponent
{
    private const int CellPadding = 8;
    private const int ScrollbarWidth = 8;
    private const int WheelDeltaPerRow = 120;
    private readonly SpriteFont _font;
    private readonly string[] _columnHeaders;
    private readonly List<string[]> _rows = [];
    private int _firstVisibleRow;
    private int _wheelRemainder;

    public ScrollableTable(
        int x,
        int y,
        int width,
        int height,
        SpriteFont font,
        IEnumerable<string> columnHeaders,
        IEnumerable<IEnumerable<string>> rows) : base(x, y, width, height)
    {
        _font = font ?? throw new ArgumentNullException(nameof(font));
        ArgumentNullException.ThrowIfNull(columnHeaders);
        _columnHeaders = columnHeaders.ToArray();
        if (_columnHeaders.Length == 0)
            throw new ArgumentException("At least one column header is required.", nameof(columnHeaders));

        SetRows(rows);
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
        _firstVisibleRow = ClampFirstVisibleRow(_firstVisibleRow);
    }

    public override void ResizeGUI()
    {
        base.ResizeGUI();
        _firstVisibleRow = ClampFirstVisibleRow(_firstVisibleRow);
    }

    public void SetRows(IEnumerable<IEnumerable<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        List<string[]> updatedRows = [];

        foreach (IEnumerable<string> row in rows)
        {
            if (row is null)
                throw new ArgumentException("Rows cannot contain null values.", nameof(rows));

            string[] cells = row.ToArray();
            if (cells.Length != _columnHeaders.Length)
            {
                throw new ArgumentException(
                    $"Each row must contain exactly {_columnHeaders.Length} cells.",
                    nameof(rows));
            }

            updatedRows.Add(cells);
        }

        _rows.Clear();
        _rows.AddRange(updatedRows);
        _firstVisibleRow = ClampFirstVisibleRow(_firstVisibleRow);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (!Hover())
            return;

        _wheelRemainder += Core.Input.Mouse.ScrollWheelDelta;
        int rowsToScroll = _wheelRemainder / WheelDeltaPerRow;
        _wheelRemainder %= WheelDeltaPerRow;
        _firstVisibleRow = ClampFirstVisibleRow(_firstVisibleRow - rowsToScroll);
    }

    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        int rowHeight = Math.Max(_font.LineSpacing + CellPadding, 1);
        int headerHeight = rowHeight;
        int viewportHeight = Math.Max(0, RenderTarget.Height - headerHeight);
        int visibleRowCount = viewportHeight / rowHeight;
        int maxFirstVisibleRow = Math.Max(0, _rows.Count - visibleRowCount);
        _firstVisibleRow = Math.Clamp(_firstVisibleRow, 0, maxFirstVisibleRow);

        bool showScrollbar = maxFirstVisibleRow > 0;
        int contentWidth = Math.Max(0, RenderTarget.Width - (showScrollbar ? ScrollbarWidth : 0));
        int columnCount = _columnHeaders.Length;
        int baseColumnWidth = contentWidth / columnCount;

        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
        spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(0, 0, contentWidth, headerHeight), new Color(65, 56, 68));

        for (int column = 0; column < columnCount; column++)
        {
            int left = column * baseColumnWidth;
            int right = column == columnCount - 1 ? contentWidth : left + baseColumnWidth;
            DrawCellText(spriteBatch, _columnHeaders[column], left, right, 0, headerHeight);
        }

        spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(0, headerHeight - 1, contentWidth, 1), Color.Tan);

        for (int visibleRow = 0; visibleRow < visibleRowCount; visibleRow++)
        {
            int rowIndex = _firstVisibleRow + visibleRow;
            if (rowIndex >= _rows.Count)
                break;

            int top = headerHeight + visibleRow * rowHeight;
            Color rowColor = rowIndex % 2 == 0 ? new Color(48, 44, 52) : new Color(58, 52, 62);
            spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(0, top, contentWidth, rowHeight), rowColor);

            for (int column = 0; column < columnCount; column++)
            {
                int left = column * baseColumnWidth;
                int right = column == columnCount - 1 ? contentWidth : left + baseColumnWidth;
                DrawCellText(spriteBatch, _rows[rowIndex][column] ?? string.Empty, left, right, top, rowHeight);
            }
        }

        if (showScrollbar && viewportHeight > 0)
            DrawScrollbar(spriteBatch, contentWidth, headerHeight, viewportHeight, visibleRowCount, maxFirstVisibleRow);

        spriteBatch.End();
    }

    private void DrawCellText(SpriteBatch spriteBatch, string text, int left, int right, int top, int height)
    {
        int availableWidth = Math.Max(0, right - left - CellPadding * 2);
        string fittedText = FitText(text, availableWidth);
        spriteBatch.DrawString(
            _font,
            fittedText,
            new Vector2(left + CellPadding, top + (height - _font.LineSpacing) / 2f),
            Color.White);
    }

    private string FitText(string text, int availableWidth)
    {
        if (_font.MeasureString(text).X <= availableWidth)
            return text;

        const string ellipsis = "...";
        if (_font.MeasureString(ellipsis).X > availableWidth)
            return string.Empty;

        int length = text.Length;
        while (length > 0 && _font.MeasureString(text[..length] + ellipsis).X > availableWidth)
            length--;

        return text[..length] + ellipsis;
    }

    private void DrawScrollbar(
        SpriteBatch spriteBatch,
        int contentWidth,
        int top,
        int viewportHeight,
        int visibleRowCount,
        int maxFirstVisibleRow)
    {
        int scrollbarX = contentWidth;
        int thumbHeight = Math.Max(12, viewportHeight * visibleRowCount / _rows.Count);
        thumbHeight = Math.Min(thumbHeight, viewportHeight);
        int scrollableHeight = viewportHeight - thumbHeight;
        int thumbTop = top + (maxFirstVisibleRow == 0
            ? 0
            : scrollableHeight * _firstVisibleRow / maxFirstVisibleRow);

        spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(scrollbarX, top, ScrollbarWidth, viewportHeight), new Color(35, 32, 38));
        spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(scrollbarX, thumbTop, ScrollbarWidth, thumbHeight), Color.Tan);
    }

    private int ClampFirstVisibleRow(int firstVisibleRow)
    {
        int rowHeight = Math.Max(_font.LineSpacing + CellPadding, 1);
        int visibleRowCount = Math.Max(0, (Rectangle.Height - rowHeight) / rowHeight);
        return Math.Clamp(firstVisibleRow, 0, Math.Max(0, _rows.Count - visibleRowCount));
    }
}
