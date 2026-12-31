#nullable enable

using System;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;

namespace TheUnbornQueen.GamePlaySystems.Starships.Components;

public sealed record ComponentDefinition
{
    public required string ComponentID { get; init; }

    public required string Name { get; init; }

    public required float Mass { get; init; }

    public required GridPosition3D GridSize { get; init; }

    public required RotationMode RotationMode { get; init; }

    public bool Equals(ComponentDefinition? other)
    {
        return other is not null &&
            string.Equals(
                ComponentID,
                other.ComponentID,
                StringComparison.Ordinal);
    }

    public override int GetHashCode()
    {
        return StringComparer.Ordinal.GetHashCode(ComponentID);
    }
}
