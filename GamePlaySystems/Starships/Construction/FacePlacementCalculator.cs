using Microsoft.Xna.Framework;
using System;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Interactions;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public sealed class FacePlacementCalculator
{
    private const float NormalTolerance = 0.001f;

    public bool TryCalculate(
        ComponentFaceHit hit,
        ComponentDefinition definition,
        ComponentPlacement3D currentPlacement,
        ConstructionGrid3D grid,
        out ComponentPlacement3D placement)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(grid);

        placement = currentPlacement;

        // Only axis-aligned faces are supported for now.
        if (!TryGetFaceDirection(hit.Normal, out GridPosition3D direction))
            return false;

        GridPosition3D size =
            currentPlacement.GetRotatedSize(definition);

        if (size.X <= 0 || size.Y <= 0 || size.Z <= 0)
            return false;

        // Move slightly outside the face so Floor selects
        // the neighboring cell rather than the hit component.
        Vector3 outsidePosition =
            hit.Position + hit.Normal * (grid.CellSize * 0.001f);

        GridPosition3D adjacentCell =
            grid.LocalToGrid(outsidePosition);

        int x = adjacentCell.X;
        int y = adjacentCell.Y;
        int z = adjacentCell.Z;

        // For a negative-facing attachment, the neighboring
        // cell is the maximum-side cell of the new footprint.
        if (direction.X < 0)
            x -= size.X - 1;

        if (direction.Y < 0)
            y -= size.Y - 1;

        if (direction.Z < 0)
            z -= size.Z - 1;

        placement = currentPlacement.MoveTo(
            new GridPosition3D(x, y, z));

        return true;
    }

    private static bool TryGetFaceDirection(
        Vector3 normal,
        out GridPosition3D direction)
    {
        direction = GridPosition3D.Zero;

        if (normal.LengthSquared() < 0.000001f)
            return false;

        normal.Normalize();

        Vector3 absolute = new(
            MathF.Abs(normal.X),
            MathF.Abs(normal.Y),
            MathF.Abs(normal.Z));

        // X-facing surface.
        if (absolute.X > 1f - NormalTolerance)
        {
            direction = new GridPosition3D(
                Math.Sign(normal.X), 0, 0);

            return true;
        }

        // Y-facing surface.
        if (absolute.Y > 1f - NormalTolerance)
        {
            direction = new GridPosition3D(
                0, Math.Sign(normal.Y), 0);

            return true;
        }

        // Z-facing surface.
        if (absolute.Z > 1f - NormalTolerance)
        {
            direction = new GridPosition3D(
                0, 0, Math.Sign(normal.Z));

            return true;
        }

        return false;
    }
}