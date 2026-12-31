using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public interface ISceneTheme
{
    void Initialize(GUIComponent parent, BaseGameMap map, SpriteFont headingFont, SpriteFont bodyFont);
    void SetTimeStatus(string status);
    void SetSelection(string unitName, string unitDetails);
    void UpdateSelectionData(SelectionData data);
    void Resize(BaseGameMap map);
    void UpdateTileHighlights(BaseGameMap map, HashSet<Point> reachableTiles, HashSet<Point> attackTiles);
}

public abstract class SceneTheme : ISceneTheme
{
    protected Container[,] TileHighlights { get; private set; }

    public void Initialize(GUIComponent parent, BaseGameMap map, SpriteFont headingFont, SpriteFont bodyFont)
    {
        InitializeTheme(parent, map, headingFont, bodyFont);
        CreateTileHighlightComponents(map);
    }

    protected abstract void InitializeTheme(GUIComponent parent, BaseGameMap map, SpriteFont headingFont, SpriteFont bodyFont);

    public abstract void SetTimeStatus(string status);
    public abstract void SetSelection(string unitName, string unitDetails);
    public abstract void UpdateSelectionData(SelectionData data);

    public void Resize(BaseGameMap map)
    {
        UpdateTileHighlightBounds(map);
    }

    public void UpdateTileHighlights(BaseGameMap map, HashSet<Point> reachableTiles, HashSet<Point> attackTiles)
    {
        for (int y = 0; y < map.Rows; y++)
        {
            for (int x = 0; x < map.Columns; x++)
            {
                Point tile = new(x, y);
                Container highlight = TileHighlights[x, y];
                if (attackTiles.Contains(tile))
                {
                    highlight.BackgroundColor = Color.Red;
                    highlight.BackgroundOpacity = 0.5f;
                    highlight.IsVisible = true;
                }
                else if (reachableTiles.Contains(tile))
                {
                    highlight.BackgroundColor = Color.CornflowerBlue;
                    highlight.BackgroundOpacity = 0.35f;
                    highlight.IsVisible = true;
                }
                else
                {
                    highlight.IsVisible = false;
                }
            }
        }
    }

    protected TextBox CreateHudLabel(
        Container parent,
        string text,
        SpriteFont font,
        Color color,
        float x,
        float y,
        float width,
        float height)
    {
        TextBox label = new(0, 0, text, font, width, height)
        {
            BackgroundOpacity = 0f,
            TextColor = color
        };
        parent.AddChild(label);
        label.MoveToPositionRelativeToParent(x, y);
        label.Text = text;
        return label;
    }

    private void CreateTileHighlightComponents(BaseGameMap map)
    {
        TileHighlights = new Container[map.Columns, map.Rows];
        for (int y = 0; y < map.Rows; y++)
        {
            for (int x = 0; x < map.Columns; x++)
            {
                Container highlight = new(Color.CornflowerBlue, 1, 1)
                {
                    BackgroundOpacity = 0f,
                    IsVisible = false
                };
                map.AddChild(highlight);
                TileHighlights[x, y] = highlight;
            }
        }

        UpdateTileHighlightBounds(map);
    }

    private void UpdateTileHighlightBounds(BaseGameMap map)
    {
        if (TileHighlights == null)
            return;

        for (int y = 0; y < map.Rows; y++)
        {
            for (int x = 0; x < map.Columns; x++)
            {
                TileHighlights[x, y].SetBounds(
                    (int)(x * map.TileWidth),
                    (int)(y * map.TileHeight),
                    Math.Max(1, (int)map.TileWidth),
                    Math.Max(1, (int)map.TileHeight));
            }
        }
    }
}
