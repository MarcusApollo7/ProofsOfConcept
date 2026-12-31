using Microsoft.Xna.Framework;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Interactions;

public readonly record struct ComponentFaceHit(
    StarshipComponent Component,
    Vector3 Position,
    Vector3 Normal,
    float Distance)
{
    public Vector3 LocalPosition =>
        Vector3.Transform(
            Position - Component.LocalPosition,
            Quaternion.Inverse(Component.Rotation));

    public Vector3 LocalNormal =>
        Vector3.Transform(
            Normal,
            Quaternion.Inverse(Component.Rotation));
}