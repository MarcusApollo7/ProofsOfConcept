using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheUnbornQueen.CoreSystems.Graphics.Rendering;

public sealed class LineRenderer3D : IDisposable
{
    private readonly GraphicsDevice _device;
    private readonly BasicEffect _effect;

    public LineRenderer3D(GraphicsDevice device)
    {
        _device = device ??
            throw new ArgumentNullException(nameof(device));

        _effect = new BasicEffect(device)
        {
            VertexColorEnabled = true,
            LightingEnabled = false,
            TextureEnabled = false,
            World = Matrix.Identity
        };
    }

    public void DrawLines(
        VertexPositionColor[] vertices,
        Matrix view,
        Matrix projection,
        bool depthTest = true)
    {
        ArgumentNullException.ThrowIfNull(vertices);

        if (vertices.Length == 0)
            return;

        if (vertices.Length % 2 != 0)
        {
            throw new ArgumentException(
                "LineList requires an even number of vertices.",
                nameof(vertices));
        }

        _effect.View = view;
        _effect.Projection = projection;

        _device.BlendState = BlendState.Opaque;
        _device.RasterizerState = RasterizerState.CullNone;

        _device.DepthStencilState = depthTest
            ? DepthStencilState.DepthRead
            : DepthStencilState.None;

        foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();

            _device.DrawUserPrimitives(
                PrimitiveType.LineList,
                vertices,
                0,
                vertices.Length / 2);
        }
    }

    public void Dispose()
    {
        _effect.Dispose();
    }
}