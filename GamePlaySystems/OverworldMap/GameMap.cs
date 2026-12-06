using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Graphics;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems.OverworldMap;

public class GameMap: GUIComponent
{
    private string TileMapString {get; }
    private Tilemap TileMap {get; set; }
    private MapTile[] _tiles;
    public List<MapTile> Tiles {get => [.. _tiles]; set => _tiles = [.. value]; }
    public int MapWidth {get => TileMap.Columns; }
    public int MapHeight {get => TileMap.Rows; }
    public GameMap(string tileMapString)
    {
        TileMapString = tileMapString;
    }
    public void LoadContent()
    {
        TileMap = Tilemap.FromFile(Content, "images/" + TileMapString);
        TileMap.Scale = Helper.Scale;
        List<MapTile> tiles = [];
        for(int i = 0; i < MapHeight; i++)
        {
            for(int j = 0; j < MapWidth; j++)
            {
                TileLocation tileLocation = new(j, i);
                tiles.Add(new(tileLocation, TileMap.GetTile(j, i), TileMap.GetTileWalkable(j, i)));
            }
        }
        _tiles = [.. tiles];
    }
    public MapTile GetTileByCoords(TileLocation location)
    {
        return GetTileByCoords(location.X, location.Y);
    }
    public MapTile GetTileByCoords(int x_index, int y_index)
    {
        int index = y_index * MapWidth + x_index;
        return _tiles[index];
    }
}