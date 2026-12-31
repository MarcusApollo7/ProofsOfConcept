using Microsoft.Xna.Framework;
using System;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.Rendering;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.Rendering;

public sealed class StarshipRenderer3D
{
    private readonly CubeRenderer _cubeRenderer;

    public bool ShowOutlines { get; set; } = true;

    public bool ShowCenterOfMass { get; set; } = true;
    public Guid? SelectedComponentId { get; set; }
    public StarshipRenderer3D(CubeRenderer cubeRenderer)
    {
        _cubeRenderer = cubeRenderer
            ?? throw new ArgumentNullException(nameof(cubeRenderer));
    }

    public void Draw(
        StarshipObject ship,
        ShipBuilder builder,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(camera);

        foreach (StarshipComponent component in ship.Components)
        {
            DrawComponent(component, grid, camera);
        }

        if (ShowCenterOfMass && ship.TotalMass > 0f)
        {
            DrawCenterOfMass(ship, camera);
        }

    }

    public void DrawBodies(
        StarshipObject ship,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        foreach (StarshipComponent component in ship.Components)
        {
            Vector3 size = grid.GetPhysicalSize(
                component.Definition.GridSize);

            Color color = GetComponentColor(component);

            if (SelectedComponentId == component.Id)
            {
                color = Color.Lerp(
                    color,
                    Color.Yellow,
                    0.45f);
            }

            _cubeRenderer.DrawSolid(
                component.LocalPosition,
                size,
                component.Rotation,
                color,
                camera.View,
                camera.Projection);
        }
    }

    public void DrawOutlines(
        StarshipObject ship,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        foreach (StarshipComponent component in ship.Components)
        {
            Vector3 size = grid.GetPhysicalSize(
                component.Definition.GridSize);

            bool selected =
                SelectedComponentId == component.Id;

            _cubeRenderer.DrawOutline(
                component.LocalPosition,
                size,
                component.Rotation,
                selected ? Color.Yellow : Color.Black,
                camera.View,
                camera.Projection,
                depthTest: !selected);
        }
    }

    private void DrawComponent(
        StarshipComponent component,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        // Use the ORIGINAL dimensions.
        // CubeRenderer applies the component's rotation.
        Vector3 size = grid.GetPhysicalSize(
            component.Definition.GridSize);

        Color color = GetComponentColor(component);

        if (SelectedComponentId == component.Id)
        {
            color = Color.Lerp(
                color,
                Color.Yellow,
                0.55f);
        }

        _cubeRenderer.Draw(
            position: component.LocalPosition,
            size: size,
            rotation: component.Rotation,
            color: color,
            view: camera.View,
            projection: camera.Projection,
            drawOutline: ShowOutlines);
    }

    private void DrawCenterOfMass(
        StarshipObject ship,
        OrbitCamera3D camera)
    {
        _cubeRenderer.Draw(
            position: ship.CenterOfMass,
            size: new Vector3(0.2f),
            rotation: Quaternion.Identity,
            color: Color.Yellow,
            view: camera.View,
            projection: camera.Projection,
            drawOutline: false);
    }

    private static Color GetComponentColor(
        StarshipComponent component)
    {
        string id = component.Definition.ComponentID;

        Color color;

        if (id.Contains("engine", StringComparison.OrdinalIgnoreCase))
        {
            color = Color.OrangeRed;
        }
        else if (id.Contains("hull", StringComparison.OrdinalIgnoreCase))
        {
            color = Color.SteelBlue;
        }
        else if (id.Contains("tank", StringComparison.OrdinalIgnoreCase))
        {
            color = Color.ForestGreen;
        }
        else
        {
            color = Color.Gray;
        }

        // Visually distinguish disabled components.
        if (!component.IsEnabled)
        {
            color = Color.Lerp(color, Color.DarkGray, 0.6f);
        }

        // Darken damaged components.
        float condition = MathHelper.Clamp(
            component.Condition,
            0f,
            1f);

        return Color.Lerp(
            Color.DarkRed,
            color,
            condition);
    }
}
