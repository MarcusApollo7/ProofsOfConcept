using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics.CodeAnalysis;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Graphics;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems.OverworldMap;

public class MapTile : GUIComponent
{
    public TileLocation TileLocation { get; }
    public bool Walkable { get; }
    private bool _currentlyWalkable;
    public bool CurrentlyWalkable { get => _currentlyWalkable; set => _currentlyWalkable = value; }
    public MapTile(TileLocation tileLocation, TextureRegion textureRegion, bool walkable) : base()
    {
        Sprite = new(textureRegion);
        Walkable = walkable;
        _currentlyWalkable = walkable;
        Sprite.LayerDepth = GameGraphicsConstants.MapDepth;
        TileLocation = tileLocation;
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Hover();
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        
    }
}

public class TileLocation(int x, int y)
{
    public int X { get; set; } = x;
    public int Y { get; set; } = y;
    public static TileLocation operator +(TileLocation a, TileLocation b)
    {
        return new(a.X + b.X, a.Y + b.Y); // returns a component-wise sum
    }
    public static TileLocation operator -(TileLocation a, TileLocation b)
    {
        return new(a.X - b.X, a.Y - b.Y); // returns a component-wise difference
    }
    public Point ToLocalScreenPosition()
    {
        return new((int)(X * Helper.RenderedTileWidth), (int)(Y * Helper.RenderedTileHeight));
    }
    public Point GetCenter()
    {
        return new(
            X * (int)Helper.RenderedTileWidth + (int)Helper.RenderedTileWidth / 2,
            Y * (int)Helper.RenderedTileHeight + (int)Helper.RenderedTileHeight / 2);
    }
}