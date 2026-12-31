using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheUnbornQueen.CoreSystems.Graphics.Rendering;

public sealed class CubeRenderer : IDisposable
{
    private readonly GraphicsDevice _device;
    private readonly BasicEffect _effect;

    private readonly VertexPositionColor[] _vertices;
    private readonly short[] _triangleIndices;
    private readonly short[] _lineIndices;

    public CubeRenderer(GraphicsDevice device)
    {
        _device = device;

        _effect = new BasicEffect(device)
        {
            VertexColorEnabled = true,
            LightingEnabled = false,
            TextureEnabled = false
        };

        // Unit cube centered at the origin.
        Vector3[] corners =
        {
            new(-0.5f, -0.5f, -0.5f),
            new( 0.5f, -0.5f, -0.5f),
            new( 0.5f,  0.5f, -0.5f),
            new(-0.5f,  0.5f, -0.5f),

            new(-0.5f, -0.5f,  0.5f),
            new( 0.5f, -0.5f,  0.5f),
            new( 0.5f,  0.5f,  0.5f),
            new(-0.5f,  0.5f,  0.5f)
        };

        _vertices = new VertexPositionColor[8];

        for (int i = 0; i < 8; i++)
        {
            _vertices[i] = new VertexPositionColor(
                corners[i],
                Color.White);
        }

        // Six faces, two triangles per face.
        _triangleIndices = new short[]
        {
            0, 1, 2, 0, 2, 3,
            5, 4, 7, 5, 7, 6,
            4, 0, 3, 4, 3, 7,
            1, 5, 6, 1, 6, 2,
            3, 2, 6, 3, 6, 7,
            4, 5, 1, 4, 1, 0
        };

        // Twelve edges, two indices per edge.
        _lineIndices = new short[]
        {
            0, 1,
            1, 2,
            2, 3,
            3, 0,

            4, 5,
            5, 6,
            6, 7,
            7, 4,

            0, 4,
            1, 5,
            2, 6,
            3, 7
        };
    }

    public void Draw(
        Vector3 position,
        Vector3 size,
        Quaternion rotation,
        Color color,
        Matrix view,
        Matrix projection,
        bool drawOutline = true)
    {
        // Scale, rotate, then translate.
        Matrix world =
            Matrix.CreateScale(size) *
            Matrix.CreateFromQuaternion(rotation) *
            Matrix.CreateTranslation(position);

        _effect.World = world;
        _effect.View = view;
        _effect.Projection = projection;

        _device.BlendState = BlendState.Opaque;
        _device.DepthStencilState = DepthStencilState.Default;
        _device.RasterizerState = RasterizerState.CullNone;

        // Draw solid cube.
        _effect.DiffuseColor = color.ToVector3();

        foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();

            _device.DrawUserIndexedPrimitives(
                PrimitiveType.TriangleList,
                _vertices,
                0,
                _vertices.Length,
                _triangleIndices,
                0,
                _triangleIndices.Length / 3);
        }

        if (!drawOutline)
            return;

        // Draw the cube edges.
        // DepthRead avoids writing edge pixels into the depth buffer.
        _device.DepthStencilState = DepthStencilState.DepthRead;

        _effect.DiffuseColor = Color.Black.ToVector3();

        foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();

            _device.DrawUserIndexedPrimitives(
                PrimitiveType.LineList,
                _vertices,
                0,
                _vertices.Length,
                _lineIndices,
                0,
                _lineIndices.Length / 2);
        }
    }

    public void Dispose()
    {
        _effect.Dispose();
    }
}