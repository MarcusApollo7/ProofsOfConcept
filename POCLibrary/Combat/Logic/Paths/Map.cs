using System.Diagnostics;
using POCLibrary.Combat.Graphics;
using POCLibrary.Graphics;

namespace POCLibrary.Combat.Logic.Paths;

public class MapAStar
{
    private readonly Location[,] _map;
    private readonly GameMap _gameMap;
    public int Xdim {get => _map.GetLength(1); }
    public int Ydim {get => _map.GetLength(0); }

    public MapAStar(GameMap gameMap)
    {
        _gameMap = gameMap;
        int MapWidth = _gameMap.MapWidth;
        int MapHeight = _gameMap.MapHeight;
        _map = new Location[MapHeight, MapWidth];
        for (int i = 0; i < MapWidth; i++)
        {
            for (int j = 0; j < MapHeight; j++)
            {
                _map[j, i] = new(i, j);
            }
        }
    }
    public Location GetLocation(int x_index, int y_index)
    {
        if (Xdim > x_index && Ydim > y_index && x_index >= 0 && y_index >= 0)
        {
            Location location = _map[y_index, x_index];
            if (_gameMap.GetTileByCoords(x_index, y_index).CurrentlyWalkable)
            {
                return location;
            }
            else
            {
                return null;
            }
        }
        else 
            return null;
    }
}