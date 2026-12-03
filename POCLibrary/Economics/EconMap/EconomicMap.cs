using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using POCLibrary.Combat.Logic.Paths;
using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.EconMap;

public class EconomicMap
{
    List<EconNode> Nodes = [];
    readonly decimal MaxTravelDistance = 1.5M;
    public EconomicMap(List<Settlement> nodeLocations)
    {
        foreach(EconNode location in nodeLocations)
        {
            Nodes.Add(location);
        }
        GenerateConnections();
    }
    public void GenerateConnections()
    {
        foreach(EconNode node in Nodes)
        {
            for(int i = 0; i < Nodes.Count; i++)
            {
                decimal distance = GetDistanceBetween(node, Nodes[i]);
                if (distance > 0 && distance <= MaxTravelDistance)
                {
                    node.ConnectionDistance[Nodes[i]] = distance;
                }
            }
        }
    }
    public List<EconNode> RouteTrade(EconNode start, EconNode end)
    {
        List<EconNode> open = [start];
        List<EconNode> closed = [];
        EconNode current;
        while (open.Count > 0)
        {
            var lowest = open.Min(l => l.F);
            current = open.First(l => l.F == lowest);
            // add the current square to the closed list
            closed.Add(current);
            // remove it from the open list
            open.Remove(current);
            if (closed.FirstOrDefault(l => l.Location == end.Location) != null)
            {
                return closed;
            }
            Dictionary<EconNode, decimal> adjacentNodes = current.ConnectionDistance;
            foreach(var (node, distanceCost) in adjacentNodes)
            {
                if (node == null)
                    continue;
                else if (closed.Contains(node))
                    continue;
                else if (!open.Contains(node))
                {
                    node.G = GetDistanceBetween(start, end);
                    node.H = ComputeHScore(node, end);
                    node.F = node.H + node.G;

                    open.Insert(0, node);
                }
            }
        }
        return null;
    }
    private decimal ComputeHScore(EconNode currentNode, EconNode target)
    {
        return GetDistanceBetween(currentNode, target);
    }
    public static decimal GetDistanceBetween(EconNode A, EconNode B)
    {
        return (decimal)Math.Sqrt(Math.Pow((double)(A.X - B.X), 2) + Math.Pow((double)(A.Y - B.Y), 2) + Math.Pow((double)(A.Z - B.Z), 2));
    }
    public override string ToString()
    {
        string output = "EconomicMap\n";
        foreach(EconNode node in Nodes)
        {
            output+= "\n" + node.ToString();
        }
        return output;
    }

}

public abstract class EconNode(string name, decimal x, decimal y, decimal z)
{
    public string Name {get; set;} = name;
    public decimal F; // Used for AStar pathfinder
    public decimal G; // Used for AStar pathfinder
    public decimal H; // Used for AStar pathfinder
    public decimal X {get; set;} = x; // X postion [-2.5, 2.5]
    public decimal Y {get; set;} = y; // Y position [-5, 5]
    public decimal Z {get; set;} = z; // Z position [-2.5, 2.5]
    public Tuple<decimal, decimal, decimal> Location {get => new(X, Y, Z); }
    public Dictionary<EconNode, decimal> ConnectionDistance = [];
    public override string ToString()
    {
        string output = $"Name: {Name}, X: {X}, Y: {Y}, Z: {Z}";
        foreach(var (node, distance) in ConnectionDistance)
        {
            output += $"\n\t {node.Name}: {distance}";
        }
        return output;
    }
}