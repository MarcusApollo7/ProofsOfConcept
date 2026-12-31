using System;
using Microsoft.Xna.Framework;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;


public sealed class ConstructionGrid3D
{
    public float CellSize { get; }

    public ConstructionGrid3D(float cellSize = 1f)
    {
        if (!float.IsFinite(cellSize) || cellSize <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cellSize));
        }

        CellSize = cellSize;
    }

    public Vector3 GridToLocal(GridPosition3D position)
    {
        return position.ToVector3() * CellSize;
    }

    public GridPosition3D LocalToGrid(Vector3 position)
    {
        return new GridPosition3D(
            (int)MathF.Floor(position.X / CellSize),
            (int)MathF.Floor(position.Y / CellSize),
            (int)MathF.Floor(position.Z / CellSize));
    }

    public Vector3 GetPhysicalSize(GridPosition3D size)
    {
        if (size.X <= 0 || size.Y <= 0 || size.Z <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size));
        }

        return size.ToVector3() * CellSize;
    }

    public Vector3 GetComponentCenter(
        GridPosition3D position,
        GridPosition3D size)
    {
        return GridToLocal(position)
            + GetPhysicalSize(size) * 0.5f;
    }
}