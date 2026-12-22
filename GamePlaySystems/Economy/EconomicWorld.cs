using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheUnbornQueen.GamePlaySystems.Economy;

public class EconomicWorld
{
    public EconomicMap Map { get; }
    public IReadOnlyDictionary<string, Settlement> SettlementsByNodeId => _settlements;

    private readonly Dictionary<string, Settlement> _settlements = new(StringComparer.OrdinalIgnoreCase);

    public EconomicWorld(EconomicMap map)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
    }

    public void AddSettlement(Settlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);

        if (!Map.Nodes.Any(node =>
            string.Equals(node.Id, settlement.NodeId, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException($"Unknown map node '{settlement.NodeId}'.", nameof(settlement));
        }

        _settlements.Add(settlement.NodeId, settlement);
    }

    public bool TryGetSettlement(string nodeId, out Settlement settlement) =>
        _settlements.TryGetValue(nodeId, out settlement);
}
