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
        bool drawOutline = true,
        float opacity = 1f,
        Color? outlineColor = null)
    {
        // Validate dimensions.
        if (size.X <= 0f || size.Y <= 0f || size.Z <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Cube dimensions must be positive.");
        }

        opacity = MathHelper.Clamp(opacity, 0f, 1f);

        if (opacity <= 0f)
            return;

        // Build the world transformation.
        // Scale -> Rotate -> Translate.
        Matrix world =
            Matrix.CreateScale(size) *
            Matrix.CreateFromQuaternion(rotation) *
            Matrix.CreateTranslation(position);

        // Configure the effect.
        _effect.World = world;
        _effect.View = view;
        _effect.Projection = projection;

        _effect.VertexColorEnabled = true;
        _effect.LightingEnabled = false;
        _effect.TextureEnabled = false;

        // Save the graphics device's current states.
        BlendState previousBlendState = _device.BlendState;
        DepthStencilState previousDepthState = _device.DepthStencilState;
        RasterizerState previousRasterizerState = _device.RasterizerState;

        try
        {
            bool isTransparent = opacity < 1f;

            // Configure blending.
            _device.BlendState = isTransparent
                ? BlendState.NonPremultiplied
                : BlendState.Opaque;

            // Transparent geometry tests depth but doesn't write it.
            _device.DepthStencilState = isTransparent
                ? DepthStencilState.DepthRead
                : DepthStencilState.Default;

            // Draw both sides of the cube faces.
            _device.RasterizerState = RasterizerState.CullNone;

            // Set the cube's appearance.
            _effect.DiffuseColor = color.ToVector3();
            _effect.Alpha = opacity;

            // Draw the solid cube.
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

            // Configure outline rendering.
            _device.BlendState = BlendState.Opaque;

            // Test against existing depth without modifying it.
            _device.DepthStencilState = DepthStencilState.DepthRead;

            _effect.DiffuseColor =
                (outlineColor ?? Color.Black).ToVector3();

            _effect.Alpha = 1f;

            // Draw all 12 cube edges.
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
        finally
        {
            // Reset the effect's temporary values.
            _effect.Alpha = 1f;
            _effect.DiffuseColor = Vector3.One;

            // Restore the previous graphics states.
            _device.BlendState = previousBlendState;
            _device.DepthStencilState = previousDepthState;
            _device.RasterizerState = previousRasterizerState;
        }
    }
    private static Matrix CreateWorldMatrix(
    Vector3 position,
    Vector3 size,
    Quaternion rotation)
    {
        if (size.X <= 0f || size.Y <= 0f || size.Z <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(size),
                "Cube dimensions must be positive.");
        }

        return Matrix.CreateScale(size) *
               Matrix.CreateFromQuaternion(rotation) *
               Matrix.CreateTranslation(position);
    }

    public void DrawSolid(
    Vector3 position,
    Vector3 size,
    Quaternion rotation,
    Color color,
    Matrix view,
    Matrix projection,
    float opacity = 1f)
    {
        opacity = MathHelper.Clamp(opacity, 0f, 1f);

        if (opacity <= 0f)
            return;

        Matrix world = CreateWorldMatrix(
            position,
            size,
            rotation);

        _effect.World = world;
        _effect.View = view;
        _effect.Projection = projection;

        _effect.DiffuseColor = color.ToVector3();
        _effect.Alpha = opacity;

        bool transparent = opacity < 1f;

        BlendState previousBlend = _device.BlendState;
        DepthStencilState previousDepth = _device.DepthStencilState;
        RasterizerState previousRasterizer = _device.RasterizerState;

        try
        {
            _device.BlendState = transparent
                ? BlendState.NonPremultiplied
                : BlendState.Opaque;

            _device.DepthStencilState = transparent
                ? DepthStencilState.DepthRead
                : DepthStencilState.Default;

            _device.RasterizerState = RasterizerState.CullNone;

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
        }
        finally
        {
            _effect.Alpha = 1f;
            _effect.DiffuseColor = Vector3.One;

            _device.BlendState = previousBlend;
            _device.DepthStencilState = previousDepth;
            _device.RasterizerState = previousRasterizer;
        }
    }

    public void DrawOutline(
    Vector3 position,
    Vector3 size,
    Quaternion rotation,
    Color color,
    Matrix view,
    Matrix projection,
    bool depthTest = true)
    {
        Matrix world = CreateWorldMatrix(
            position,
            size,
            rotation);

        _effect.World = world;
        _effect.View = view;
        _effect.Projection = projection;

        _effect.DiffuseColor = color.ToVector3();
        _effect.Alpha = 1f;

        BlendState previousBlend = _device.BlendState;
        DepthStencilState previousDepth = _device.DepthStencilState;
        RasterizerState previousRasterizer = _device.RasterizerState;

        try
        {
            _device.BlendState = BlendState.Opaque;

            _device.DepthStencilState = depthTest
                ? DepthStencilState.DepthRead
                : DepthStencilState.None;

            _device.RasterizerState = RasterizerState.CullNone;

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
        finally
        {
            _effect.Alpha = 1f;
            _effect.DiffuseColor = Vector3.One;

            _device.BlendState = previousBlend;
            _device.DepthStencilState = previousDepth;
            _device.RasterizerState = previousRasterizer;
        }
    }
    public void Dispose()
    {
        _effect.Dispose();
    }
}