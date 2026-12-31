using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;

public class MapAStar
{
    private readonly Location[,] _map;
    private readonly BaseGameMap _gameMap;
    public int Xdim {get => _map.GetLength(1); }
    public int Ydim {get => _map.GetLength(0); }
    public MapAStar(BaseGameMap gameMap)
    {
        _gameMap = gameMap;
        int MapWidth = _gameMap.Columns;
        int MapHeight = _gameMap.Rows;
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
            if (_gameMap.GetTileWalkable(x_index, y_index))
                return location;
            else
                return null;
        }
        else 
            return null;
    }
}