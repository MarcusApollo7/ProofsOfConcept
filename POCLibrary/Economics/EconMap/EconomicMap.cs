using System;
using System.Collections.Generic;
using System.Linq;
using POCLibrary.Economics.Market;

namespace POCLibrary.Economics.EconMap;

public class EconomicMap
{
    List<EconNode> Nodes;
    readonly decimal MaxTravelDistance = 1.25M;
    public EconomicMap(List<MarketLocation> nodeLocations)
    {
        foreach(MarketLocation location in nodeLocations)
        {
            Nodes.Add(new(location));
        }
    }
    public void GenerateConnections()
    {
        foreach(EconNode node in Nodes)
        {
            for(int i = 0; i < Nodes.Count; i++)
            {
                decimal distance = node.Location.GetDistanceBetween(Nodes[i].Location);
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
                    node.G = node.Location.GetDistanceBetween(start.Location);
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
        return currentNode.Location.GetDistanceBetween(target.Location);
    }

}

public class EconNode
{
    public decimal F;
    public decimal G;
    public decimal H;
    public MarketLocation Location;
    public Dictionary<EconNode, decimal> ConnectionDistance;
    public EconNode(MarketLocation nodeLocation)
    {
        Location = nodeLocation;
        ConnectionDistance = [];
    }
    public EconNode(MarketLocation nodeLocation, Dictionary<EconNode, decimal> connectionDistance)
    {
        Location = nodeLocation;
        ConnectionDistance = connectionDistance;
    }
}