using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using POCLibrary.Combat;

namespace POCLibrary.SpaceMap;

public class StellarTile : IEquatable<StellarTile>
{
    public readonly int X;
    public readonly int Y;
    public readonly int Z;
    public readonly Texture2D Texture;
    public readonly Vector3[] Corners3D = new Vector3[8];
    public bool Selected {get; set;}
    public Color SelectedColor = Color.Green;
    public StellarTile(int x, int y, int z, Texture2D texture)
    {
        X = x;
        Y = y;
        Z = z;
        Texture = texture;
    }
    public void Draw(SpriteBatch spriteBatch, Vector2 Offset, Color color)
    {
        Draw(spriteBatch, Offset, color, IsoGridMath.CalculateLayerDepth(X, Y, Z));
    }
    public void Draw(SpriteBatch spriteBatch, Vector2 Offset, Color color, float depth)
    {
        Vector2 position = Offset + IsoGridMath.GridToScreen(X, Y, Z);
        position = new Vector2((float)Math.Round(position.X), (float)Math.Round(position.Y));

        float scale = StellarMap.TileW / Texture.Width;
        spriteBatch.Draw(
            Texture,
            position,
            null,
            color,
            0f,
            new Vector2(Texture.Width / 2f, 0f),
            scale * Helper.Scale,
            SpriteEffects.None,
            depth);
    }
    public bool Equals(StellarTile other) => X == other.X && Y == other.Y && Z == other.Z;
    public override bool Equals(object obj) => obj is StellarTile other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y, Z);
    public override string ToString() => $"({X}, {Y}, {Z})";
}

public static class IsoGridMath
    {

    public static Vector2 GridToScreen(Vector3 vector)
    {
        return GridToScreen((int)vector.X, (int)vector.Y, (int)vector.Z);
    }
    /// <summary>
    /// Converts grid coordinates (X, Y) and elevation (Z) to 2D screen coordinates.
    /// </summary>
    public static Vector2 GridToScreen(int gridX, int gridY, int elevation)
    {
        float halfW = StellarMap.TileW *  Helper.Scale.X * 0.5f;
        float halfH = StellarMap.TileH * Helper.Scale.Y * 0.5f;

        float screenX = (gridX - gridY) * halfW;
        float screenY = (gridX + gridY) * halfH - (elevation * StellarMap.TileZ * Helper.Scale.Y);

        return new Vector2(screenX, screenY);
    }

    /// <summary>
    /// Inverts screen coordinates into grid coordinates on a specific elevation plane.
    /// </summary>
    public static (int x, int y) ScreenToGrid(Vector2 screenPos, float tileWidth, float tileHeight, int elevation, float heightStep)
    {
        float halfW = tileWidth * 0.5f;
        float halfH = tileHeight * 0.5f;

        // Compensate for elevation shift
        float adjustedY = screenPos.Y + (elevation * heightStep);

        float fracX = (screenPos.X / halfW + adjustedY / halfH) * 0.5f;
        float fracY = (adjustedY / halfH - screenPos.X / halfW) * 0.5f;

        return ((int)MathF.Floor(fracX), (int)MathF.Floor(fracY));
    }

    /// <summary>
    /// Calculates normalized layer depth [0.0f, 1.0f] for MonoGame's SpriteBatch.
    /// Higher grid sum (X + Y) renders on top of lower grid sum.
    /// Higher elevation (Z) renders on top of lower elevation.
    /// </summary>
    public static float CalculateLayerDepth(int gridX, int gridY, int elevation)
    {
        // Maximum possible ground depth is (maxGridDimension + maxGridDimension)
        float maxGroundDepth = StellarMap.TileW + StellarMap.TileH;
        float groundDepth = gridX + gridY;

        // Normalize ground depth into [0.0, 0.9] range
        float normalized = MathHelper.Clamp(groundDepth / maxGroundDepth, 0.0f, 0.9f);

        // Add elevation bias in remaining [0.0, 0.1] range
        float elevationBias = MathHelper.Clamp(elevation * 0.005f, 0.0f, 0.099f);

        return normalized + elevationBias;
    }
}