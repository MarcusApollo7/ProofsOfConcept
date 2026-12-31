using Microsoft.Xna.Framework;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public readonly record struct GridPosition3D(
    int X,
    int Y,
    int Z)
{
    public static GridPosition3D Zero => new(0, 0, 0);

    public static GridPosition3D operator +(
        GridPosition3D a,
        GridPosition3D b)
    {
        return new(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z);
    }

    public static GridPosition3D operator -(
        GridPosition3D a,
        GridPosition3D b)
    {
        return new(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z);
    }

    public Vector3 ToVector3()
    {
        return new Vector3(X, Y, Z);
    }
}