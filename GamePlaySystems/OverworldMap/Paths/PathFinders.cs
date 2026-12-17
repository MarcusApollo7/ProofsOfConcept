using System;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Combat;

namespace TheUnbornQueen.GamePlaySystems.OverworldMap.Paths;


public class AStar
{
    public MapAStar _map;
    public Location current = null;
    public List<Location> open = [];
    public List<Location> closed = [];
    public int g = 0;
    public AStar()
    {
        
    }
    public void Initialize(BaseGameMap gameMap)
    {
        _map = new(gameMap);
    }
    public List<TileLocation> FindPath(TileLocation Start, TileLocation target)
    {
        ResetPathFinder();

        if (_map == null)
            return null;

        Location startLocation = _map.GetLocation(Start.X, Start.Y);
        Location targetLocation = _map.GetLocation(target.X, target.Y);
        if (startLocation == null || targetLocation == null)
            return null;

        open.Add(startLocation);
        startLocation.G = 0;
        startLocation.H = ComputeHScore(startLocation.X, startLocation.Y, target.X, target.Y);
        startLocation.F = startLocation.H;

        while (open.Count > 0)
        {
            int lowest = open.Min(l => l.F);
            current = open.First(l => l.F == lowest);
            open.Remove(current);
            closed.Add(current);

            if (current.X == targetLocation.X && current.Y == targetLocation.Y)
            {
                List<TileLocation> output = [];
                for (Location? step = current; step != null; step = step.Parent)
                    output.Add(step.ToTileLocation());

                output.Reverse();
                ResetPathFinder();
                return output;
            }

            foreach (Location? tile in GetAdjacentTiles(current.X, current.Y))
            {
                if (tile == null || closed.Contains(tile))
                    continue;

                int tentativeG = current.G + 1;
                if (!open.Contains(tile))
                {
                    tile.G = tentativeG;
                    tile.H = ComputeHScore(tile.X, tile.Y, target.X, target.Y);
                    tile.F = tile.G + tile.H;
                    tile.Parent = current;
                    open.Add(tile);
                }
                else if (tentativeG < tile.G)
                {
                    tile.G = tentativeG;
                    tile.F = tile.G + tile.H;
                    tile.Parent = current;
                }
            }
        }

        ResetPathFinder();
        return null;
    }
    public static int ComputeHScore(int x, int y, int targetX, int targetY)
    {
        return Math.Abs(targetX - x) + Math.Abs(targetY - y);
    }
    public List<Location> GetAdjacentTiles(int x, int y)
    {
        
        return
            [
                _map.GetLocation(x, y - 1),
                _map.GetLocation(x, y + 1),
                _map.GetLocation(x - 1, y),
                _map.GetLocation(x + 1, y)
            ];
    }
    public List<TileLocation> GetAdjacentTiles(TileLocation tileLocation)
    {
        List<TileLocation> output = [];
        foreach(Location location in GetAdjacentTiles(tileLocation.X, tileLocation.Y))
        {
            if (location != null)
                output.Add(location.ToTileLocation());
        }
        return output;
    }
    public void ResetPathFinder()
    {
        current = null;
        open = [];
        closed = [];
        g = 0;

        if (_map == null)
            return;

        for (int y = 0; y < _map.Ydim; y++)
        {
            for (int x = 0; x < _map.Xdim; x++)
            {
                Location? location = _map.GetLocation(x, y);
                if (location != null)
                {
                    location.G = 0;
                    location.H = 0;
                    location.F = 0;
                    location.Parent = null;
                }
            }
        }
    }
    public List<TileLocation> GetReachableTiles(TileLocation start, int maxSteps)
    {
        if (_map == null || maxSteps < 0)
            return [];

        var distances = new Dictionary<(int X, int Y), int>
        {
            [(start.X, start.Y)] = 0
        };
        var frontier = new Queue<TileLocation>();
        frontier.Enqueue(start);
        while (frontier.Count > 0)
        {
            TileLocation current = frontier.Dequeue();
            int distance = distances[(current.X, current.Y)];

            if (distance == maxSteps)
                continue;

            foreach (TileLocation neighbor in GetAdjacentTiles(current))
            {
                var key = (neighbor.X, neighbor.Y);
                if (distances.ContainsKey(key))
                    continue;

                distances[key] = distance + 1;
                frontier.Enqueue(neighbor);
            }
        }

        return [.. distances.Keys.Select(tile => new TileLocation(tile.X, tile.Y))];
    }
}