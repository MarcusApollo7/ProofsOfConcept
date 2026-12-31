using System;
using Microsoft.Xna.Framework;

using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.Rendering;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;

namespace TheUnbornQueen.GamePlaySystems.Starships.Rendering;

public sealed class ComponentPreviewRenderer3D
{
    private readonly CubeRenderer _cubeRenderer;

    public float Opacity { get; set; } = 0.35f;

    public Color ValidColor { get; set; } = Color.LimeGreen;

    public Color InvalidColor { get; set; } = Color.Red;

    public bool ShowOutline { get; set; } = true;

    public ComponentPreviewRenderer3D(CubeRenderer cubeRenderer)
    {
        _cubeRenderer = cubeRenderer
            ?? throw new ArgumentNullException(nameof(cubeRenderer));
    }

    /// <summary>
    /// Draws the translucent body of the component placement preview.
    /// </summary>
    public void DrawBody(
        ComponentPlacementPreview? preview,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        if (preview is null || !preview.IsActive || !preview.HasPosition)
            return;

        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(camera);

        // Convert the proposed grid placement into meters.
        Vector3 position = preview.Placement.GetLocalCenter(
            preview.Definition,
            grid);

        // Use the component's original dimensions.
        // CubeRenderer applies the quaternion rotation.
        Vector3 size = grid.GetPhysicalSize(
            preview.Definition.GridSize);

        Quaternion rotation = preview.Placement.Rotation;

        // Green = valid placement, red = invalid placement.
        Color color = preview.IsValid
            ? ValidColor
            : InvalidColor;

        _cubeRenderer.DrawSolid(
            position: position,
            size: size,
            rotation: rotation,
            color: color,
            view: camera.View,
            projection: camera.Projection,
            opacity: MathHelper.Clamp(Opacity, 0f, 1f));
    }

    /// <summary>
    /// Draws an always-visible outline around the placement preview.
    /// </summary>
    public void DrawOutline(
        ComponentPlacementPreview? preview,
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        if (preview is null ||
            !preview.IsActive ||
            !preview.HasPosition ||
            !ShowOutline)
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(camera);

        Vector3 position = preview.Placement.GetLocalCenter(
            preview.Definition,
            grid);

        Vector3 size = grid.GetPhysicalSize(
            preview.Definition.GridSize);

        Quaternion rotation = preview.Placement.Rotation;

        Color color = preview.IsValid
            ? ValidColor
            : InvalidColor;

        _cubeRenderer.DrawOutline(
            position: position,
            size: size,
            rotation: rotation,
            color: color,
            view: camera.View,
            projection: camera.Projection,
            depthTest: false);
    }
}