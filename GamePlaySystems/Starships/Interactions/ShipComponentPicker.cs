using Microsoft.Xna.Framework;
using System;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.Interactions;

public sealed class ShipComponentPicker
{
    private const float Epsilon = 0.000001f;

    public StarshipComponent? Pick(
        Ray ray,
        StarshipObject ship,
        ConstructionGrid3D grid)
    {
        return PickFace(ray, ship, grid)?.Component;
    }

    public ComponentFaceHit? PickFace(
        Ray ray,
        StarshipObject ship,
        ConstructionGrid3D grid)
    {
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(grid);

        ComponentFaceHit? closestHit = null;
        float closestDistance = float.MaxValue;

        // Work with a normalized ray so Distance is in meters.
        if (ray.Direction.LengthSquared() < Epsilon)
            return null;

        Vector3 direction = Vector3.Normalize(ray.Direction);
        Ray normalizedRay = new(ray.Position, direction);

        foreach (StarshipComponent component in ship.Components)
        {
            Vector3 size = grid.GetPhysicalSize(
                component.Definition.GridSize);

            Vector3 halfSize = size * 0.5f;

            // Transform the ray into component-local coordinates.
            Matrix world =
                Matrix.CreateFromQuaternion(component.Rotation) *
                Matrix.CreateTranslation(component.LocalPosition);

            Matrix inverseWorld = Matrix.Invert(world);

            Vector3 localOrigin = Vector3.Transform(
                normalizedRay.Position,
                inverseWorld);

            Vector3 localDirection = Vector3.TransformNormal(
                normalizedRay.Direction,
                inverseWorld);

            Ray localRay = new(localOrigin, localDirection);

            // Calculate the exact face intersection.
            if (!TryIntersectBox(
                localRay,
                -halfSize,
                halfSize,
                out float distance,
                out Vector3 localNormal))
            {
                continue;
            }

            if (distance >= closestDistance)
                continue;

            // Intersection position in ship-local coordinates.
            Vector3 hitPosition =
                normalizedRay.Position +
                normalizedRay.Direction * distance;

            // Transform the face normal into ship-local coordinates.
            Vector3 normal = Vector3.TransformNormal(
                localNormal,
                world);

            normal.Normalize();

            closestDistance = distance;

            closestHit = new ComponentFaceHit(
                component,
                hitPosition,
                normal,
                distance);
        }

        return closestHit;
    }

    private static bool TryIntersectBox(
        Ray ray,
        Vector3 min,
        Vector3 max,
        out float distance,
        out Vector3 normal)
    {
        float tMin = float.NegativeInfinity;
        float tMax = float.PositiveInfinity;

        Vector3 enterNormal = Vector3.Zero;
        Vector3 exitNormal = Vector3.Zero;

        // Test X axis.
        if (!IntersectAxis(
            ray.Position.X,
            ray.Direction.X,
            min.X,
            max.X,
            Vector3.UnitX,
            ref tMin,
            ref tMax,
            ref enterNormal,
            ref exitNormal))
        {
            distance = 0f;
            normal = Vector3.Zero;
            return false;
        }

        // Test Y axis.
        if (!IntersectAxis(
            ray.Position.Y,
            ray.Direction.Y,
            min.Y,
            max.Y,
            Vector3.UnitY,
            ref tMin,
            ref tMax,
            ref enterNormal,
            ref exitNormal))
        {
            distance = 0f;
            normal = Vector3.Zero;
            return false;
        }

        // Test Z axis.
        if (!IntersectAxis(
            ray.Position.Z,
            ray.Direction.Z,
            min.Z,
            max.Z,
            Vector3.UnitZ,
            ref tMin,
            ref tMax,
            ref enterNormal,
            ref exitNormal))
        {
            distance = 0f;
            normal = Vector3.Zero;
            return false;
        }

        // Box is completely behind the ray.
        if (tMax < 0f)
        {
            distance = 0f;
            normal = Vector3.Zero;
            return false;
        }

        // If outside, use entry face.
        // If inside, use exit face.
        if (tMin >= 0f)
        {
            distance = tMin;
            normal = enterNormal;
        }
        else
        {
            distance = tMax;
            normal = exitNormal;
        }

        return float.IsFinite(distance);
    }

    private static bool IntersectAxis(
        float origin,
        float direction,
        float min,
        float max,
        Vector3 axis,
        ref float tMin,
        ref float tMax,
        ref Vector3 enterNormal,
        ref Vector3 exitNormal)
    {
        // Ray parallel to this pair of faces.
        if (MathF.Abs(direction) < Epsilon)
        {
            return origin >= min && origin <= max;
        }

        float inverseDirection = 1f / direction;

        float t1 = (min - origin) * inverseDirection;
        float t2 = (max - origin) * inverseDirection;

        Vector3 n1 = -axis;
        Vector3 n2 = axis;

        if (t1 > t2)
        {
            (t1, t2) = (t2, t1);
            (n1, n2) = (n2, n1);
        }

        if (t1 > tMin)
        {
            tMin = t1;
            enterNormal = n1;
        }

        if (t2 < tMax)
        {
            tMax = t2;
            exitNormal = n2;
        }

        return tMin <= tMax;
    }
}