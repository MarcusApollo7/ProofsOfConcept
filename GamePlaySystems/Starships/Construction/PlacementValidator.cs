using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public enum PlacementFailure
{
    None,
    InvalidDimensions,
    InvalidRotation,
    OverlappingComponent,
    NotConnected
}

public readonly record struct PlacementResult(
    bool IsValid,
    PlacementFailure Failure,
    string Message)
{
    public static PlacementResult Success() =>
        new(true, PlacementFailure.None, "Placement is valid.");

    public static PlacementResult Failed(
        PlacementFailure failure,
        string message) =>
        new(false, failure, message);
}

public sealed class PlacementValidator
{
    public PlacementResult Validate(
        ComponentDefinition definition,
        ComponentPlacement3D placement,
        IReadOnlyDictionary<Guid, (ComponentDefinition Definition,
                                   ComponentPlacement3D Placement)> existing,
        Guid? ignoredComponentId = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(existing);

        // 1. Validate dimensions.
        if (definition.GridSize.X <= 0 ||
            definition.GridSize.Y <= 0)
        {
            return PlacementResult.Failed(
                PlacementFailure.InvalidDimensions,
                "Component dimensions must be positive.");
        }

        // 2. Validate rotation.
        if (!IsRotationAllowed(definition, placement))
        {
            return PlacementResult.Failed(
                PlacementFailure.InvalidRotation,
                "This component does not support the selected rotation.");
        }

        // 3. Build the occupied-cell set.
        var occupiedCells = new HashSet<GridPosition3D>();

        foreach (var entry in existing)
        {
            if (entry.Key == ignoredComponentId)
                continue;

            foreach (GridPosition3D cell in entry.Value.Placement.GetOccupiedCells(
                entry.Value.Definition))
            {
                occupiedCells.Add(cell);
            }
        }

        // 4. Get proposed cells.
        var proposedCells = placement
            .GetOccupiedCells(definition)
            .ToHashSet();

        // 5. Check for overlap.
        if (proposedCells.Overlaps(occupiedCells))
        {
            return PlacementResult.Failed(
                PlacementFailure.OverlappingComponent,
                "The component overlaps an existing component.");
        }

        // 6. The first component can be placed anywhere.
        if (existing.Count == 0 ||
            (existing.Count == 1 && ignoredComponentId.HasValue &&
            existing.ContainsKey(ignoredComponentId.Value)))
        {
            return PlacementResult.Success();
        }

        // 7. Check structural adjacency.
        foreach (GridPosition3D cell in proposedCells)
        {
            if (HasAdjacentCell(cell, occupiedCells))
            {
                return PlacementResult.Success();
            }
        }

        return PlacementResult.Failed(
            PlacementFailure.NotConnected,
            "The component must connect to the existing ship.");
    }

    private static bool IsRotationAllowed(
    ComponentDefinition definition,
    ComponentPlacement3D placement)
    {
        Quaternion rotation = placement.Rotation;

        return definition.RotationMode switch
        {
            RotationMode.Fixed =>
                rotation.LengthSquared() > 0.000001f &&
                MathF.Abs(Quaternion.Dot(
                    Quaternion.Normalize(rotation),
                    Quaternion.Identity)) > 0.9999f,

            RotationMode.NinetyDegrees =>
                IsGridAlignedRotation(rotation),

            RotationMode.Free =>
                rotation.LengthSquared() > 0.000001f &&
                float.IsFinite(rotation.X) &&
                float.IsFinite(rotation.Y) &&
                float.IsFinite(rotation.Z) &&
                float.IsFinite(rotation.W),

            _ => false
        };
    }

    private static bool HasAdjacentCell(
        GridPosition3D cell,
        HashSet<GridPosition3D> occupiedCells)
    {
        return occupiedCells.Contains(cell + new GridPosition3D(1, 0, 0))
        || occupiedCells.Contains(cell + new GridPosition3D(-1, 0, 0))
        || occupiedCells.Contains(cell + new GridPosition3D(0, 1, 0))
        || occupiedCells.Contains(cell + new GridPosition3D(0, -1, 0))
        || occupiedCells.Contains(cell + new GridPosition3D(0, 0, 1))
        || occupiedCells.Contains(cell + new GridPosition3D(0, 0, -1));
    }

    private static bool IsGridAlignedRotation(Quaternion rotation)
    {
        if (rotation.LengthSquared() < 0.000001f)
            return false;

        rotation = Quaternion.Normalize(rotation);

        Matrix matrix = Matrix.CreateFromQuaternion(rotation);

        const float tolerance = 0.0001f;

        static bool IsAxisAligned(float value, float tolerance)
        {
            float absolute = MathF.Abs(value);

            return MathF.Abs(absolute) < tolerance ||
                   MathF.Abs(absolute - 1f) < tolerance;
        }

        float[] values =
        {
        matrix.M11, matrix.M12, matrix.M13,
        matrix.M21, matrix.M22, matrix.M23,
        matrix.M31, matrix.M32, matrix.M33
    };

        foreach (float value in values)
        {
            if (!float.IsFinite(value) ||
                !IsAxisAligned(value, tolerance))
            {
                return false;
            }
        }

        return true;
    }
}