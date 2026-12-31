using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.UI;

public sealed class ShipComponentSelector
{
    public StarshipComponent? FindComponent(
        Point mousePosition,
        Viewport viewport,
        OrbitCamera3D camera,
        StarshipObject ship,
        ConstructionGrid3D grid)
    {
        ArgumentNullException.ThrowIfNull(camera);
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(grid);

        // Don't select anything outside the construction viewport.
        if (!viewport.Bounds.Contains(mousePosition))
            return null;

        Ray worldRay = camera.GetMouseRay(
            mousePosition,
            viewport);

        StarshipComponent? closestComponent = null;

        float closestDistance = float.MaxValue;

        foreach (StarshipComponent component in ship.Components)
        {
            // Get the component's unrotated physical dimensions.
            Vector3 size = grid.GetPhysicalSize(
                component.Definition.GridSize);

            Vector3 halfSize = size * 0.5f;

            // Bounding box centered at the component's local origin.
            BoundingBox localBounds = new(
                -halfSize,
                halfSize);

            // Component transformation.
            Matrix world =
                Matrix.CreateFromQuaternion(component.Rotation) *
                Matrix.CreateTranslation(component.LocalPosition);

            // Transform the ray into component-local space.
            Matrix inverseWorld = Matrix.Invert(world);

            Vector3 localOrigin = Vector3.Transform(
                worldRay.Position,
                inverseWorld);

            Vector3 localDirection = Vector3.TransformNormal(
                worldRay.Direction,
                inverseWorld);

            Ray localRay = new(
                localOrigin,
                localDirection);

            // Test against the component's local bounding box.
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