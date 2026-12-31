using System;
using Microsoft.Xna.Framework;

using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.Interaction;

public sealed class ShipComponentPicker
{
    public StarshipComponent? Pick(
        Ray ray,
        StarshipObject ship,
        ConstructionGrid3D grid)
    {
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(grid);

        StarshipComponent? closestComponent = null;

        float closestDistance = float.MaxValue;

        foreach (StarshipComponent component in ship.Components)
        {
            // Get the component's original physical dimensions.
            Vector3 size = grid.GetPhysicalSize(
                component.Definition.GridSize);

            Vector3 halfSize = size * 0.5f;

            // Local bounding box centered at the origin.
            BoundingBox localBounds = new(
                -halfSize,
                halfSize);

            // Component transformation (rotation + translation).
            Matrix world =
                Matrix.CreateFromQuaternion(component.Rotation) *
                Matrix.CreateTranslation(component.LocalPosition);

            // Transform the ray into component-local coordinates.
            Matrix inverseWorld = Matrix.Invert(world);

            Vector3 localOrigin = Vector3.Transform(
                ray.Position,
                inverseWorld);

            Vector3 localDirection = Vector3.TransformNormal(
                ray.Direction,
                inverseWorld);

            Ray localRay = new(
                localOrigin,
                localDirection);

            // Test against the local bounding box.
            float? distance = localRay.Intersects(localBounds);

            if (!distance.HasValue)
                continue;

            if (distance.Value < closestDistance)
            {
                closestDistance = distance.Value;
                closestComponent = component;
            }
        }

        return closestComponent;
    }
}