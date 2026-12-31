using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.Rendering;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;

namespace TheUnbornQueen.GamePlaySystems.Starships.Rendering;

public sealed class ConstructionGridRenderer3D
{
    private readonly LineRenderer3D _lineRenderer;

    public int Radius { get; set; } = 15;

    public float Height { get; set; } = 0f;

    public Color GridColor { get; set; } =
        new Color(55, 65, 80);

    public Color XAxisColor { get; set; } =
        new Color(180, 65, 65);

    public Color ZAxisColor { get; set; } =
        new Color(65, 100, 180);

    public bool ShowAxes { get; set; } = true;

    public bool DepthTest { get; set; } = true;

    public ConstructionGridRenderer3D(
        LineRenderer3D lineRenderer)
    {
        _lineRenderer = lineRenderer
            ?? throw new ArgumentNullException(nameof(lineRenderer));
    }

    public void Draw(
        ConstructionGrid3D grid,
        OrbitCamera3D camera)
    {
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(camera);

        if (Radius <= 0)
            return;

        float cellSize = grid.CellSize;

        float extent = Radius * cellSize;

        var vertices = new List<VertexPositionColor>(
            (Radius * 2 + 1) * 4);

        for (int i = -Radius; i <= Radius; i++)
        {
            float coordinate = i * cellSize;

            // Lines parallel to the Z axis.
            Color zLineColor =
                ShowAxes && i == 0
                    ? ZAxisColor
                    : GridColor;

            vertices.Add(new VertexPositionColor(
                new Vector3(coordinate, Height, -extent),
                zLineColor));

            vertices.Add(new VertexPositionColor(
                new Vector3(coordinate, Height, extent),
                zLineColor));

            // Lines parallel to the X axis.
            Color xLineColor =
                ShowAxes && i == 0
                    ? XAxisColor
                    : GridColor;

            vertices.Add(new VertexPositionColor(
                new Vector3(-extent, Height, coordinate),
                xLineColor));

            vertices.Add(new VertexPositionColor(
                new Vector3(extent, Height, coordinate),
                xLineColor));
        }

        _lineRenderer.DrawLines(
            vertices.ToArray(),
            camera.View,
            camera.Projection,
            DepthTest);
    }
}