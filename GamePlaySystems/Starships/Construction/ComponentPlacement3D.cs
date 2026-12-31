using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public readonly record struct ComponentPlacement3D
{
    public GridPosition3D GridPosition { get; }

    public Quaternion Rotation { get; }

    public ComponentPlacement3D(
        GridPosition3D gridPosition,
        Quaternion rotation)
    {
        if (rotation.LengthSquared() < 0.000001f)
            throw new ArgumentException("Invalid rotation.");

        GridPosition = gridPosition;
        Rotation = Quaternion.Normalize(rotation);
    }

    // Preserve compatibility with our existing placement calls.
    public ComponentPlacement3D(
        GridPosition3D gridPosition,
        int quarterTurns = 0)
        : this(
            gridPosition,
            Quaternion.CreateFromAxisAngle(
                Vector3.Up,
                quarterTurns * MathHelper.PiOver2))
    {
    }

    public ComponentPlacement3D Rotate(
        RotationAxis axis,
        int quarterTurns = 1)
    {
        float angle = quarterTurns * MathHelper.PiOver2;

        Matrix additionalRotation = axis switch
        {
            RotationAxis.X => Matrix.CreateRotationX(angle),
            RotationAxis.Y => Matrix.CreateRotationY(angle),
            RotationAxis.Z => Matrix.CreateRotationZ(angle),
            _ => throw new ArgumentOutOfRangeException(nameof(axis))
        };

        // Apply rotation around the ship's axes.
        Matrix combined =
            Matrix.CreateFromQuaternion(Rotation) *
            additionalRotation;

        Quaternion result =
            Quaternion.CreateFromRotationMatrix(combined);

        return new ComponentPlacement3D(
            GridPosition,
            Quaternion.Normalize(result));
    }

    public ComponentPlacement3D MoveTo(
        GridPosition3D position)
    {
        return new ComponentPlacement3D(position, Rotation);
    }

    public GridPosition3D GetRotatedSize(
        ComponentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        GridPosition3D size = definition.GridSize;

        Matrix rotation = Matrix.CreateFromQuaternion(Rotation);

        // Each output dimension is the sum of the original
        // dimensions projected onto that world axis.
        int x = (int)MathF.Round(
            MathF.Abs(rotation.M11) * size.X +
            MathF.Abs(rotation.M21) * size.Y +
            MathF.Abs(rotation.M31) * size.Z);

        int y = (int)MathF.Round(
            MathF.Abs(rotation.M12) * size.X +
            MathF.Abs(rotation.M22) * size.Y +
            MathF.Abs(rotation.M32) * size.Z);

        int z = (int)MathF.Round(
            MathF.Abs(rotation.M13) * size.X +
            MathF.Abs(rotation.M23) * size.Y +
            MathF.Abs(rotation.M33) * size.Z);

        return new GridPosition3D(x, y, z);
    }

    public IEnumerable<GridPosition3D> GetOccupiedCells(
        ComponentDefinition definition)
    {
        GridPosition3D size = GetRotatedSize(definition);

        for (int x = 0; x < size.X; x++)
            for (int y = 0; y < size.Y; y++)
                for (int z = 0; z < size.Z; z++)
                {
                    yield return new GridPosition3D(
                        GridPosition.X + x,
                        GridPosition.Y + y,
                        GridPosition.Z + z);
                }
    }

    public Vector3 GetLocalCenter(
        ComponentDefinition definition,
        ConstructionGrid3D grid)
    {
        return grid.GetComponentCenter(
            GridPosition,
            GetRotatedSize(definition));
    }
}