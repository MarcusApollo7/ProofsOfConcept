using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public readonly record struct ComponentPlacement3D
{
    public GridPosition3D GridPosition { get; }

    public int QuarterTurns { get; }

    public Quaternion Rotation =>
        Quaternion.CreateFromAxisAngle(
            Vector3.Up,
            QuarterTurns * MathHelper.PiOver2);

    public ComponentPlacement3D(
        GridPosition3D gridPosition,
        int quarterTurns = 0)
    {
        GridPosition = gridPosition;

        QuarterTurns = ((quarterTurns % 4) + 4) % 4;
    }

    public GridPosition3D GetRotatedSize(
        ComponentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        GridPosition3D size = definition.GridSize;

        return QuarterTurns % 2 == 0
            ? size
            : new GridPosition3D(
                size.Z,
                size.Y,
                size.X);
    }

    public IEnumerable<GridPosition3D> GetOccupiedCells(
        ComponentDefinition definition)
    {
        GridPosition3D size = GetRotatedSize(definition);

        for (int x = 0; x < size.X; x++)
        {
            for (int y = 0; y < size.Y; y++)
            {
                for (int z = 0; z < size.Z; z++)
                {
                    yield return new GridPosition3D(
                        GridPosition.X + x,
                        GridPosition.Y + y,
                        GridPosition.Z + z);
                }
            }
        }
    }

    public Vector3 GetLocalCenter(
        ComponentDefinition definition,
        ConstructionGrid3D grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        return grid.GetComponentCenter(
            GridPosition,
            GetRotatedSize(definition));
    }

    public ComponentPlacement3D RotateClockwise()
    {
        return new ComponentPlacement3D(
            GridPosition,
            QuarterTurns + 1);
    }

    public ComponentPlacement3D MoveTo(
        GridPosition3D position)
    {
        return new ComponentPlacement3D(
            position,
            QuarterTurns);
    }
}