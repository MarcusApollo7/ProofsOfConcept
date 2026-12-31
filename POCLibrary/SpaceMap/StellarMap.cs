using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using POCLibrary.Combat;
using POCLibrary.Input;
using static POCLibrary.Core;

namespace POCLibrary.SpaceMap;

public class StellarMap
{
    private readonly int MapX;
    private readonly int MapY;
    private readonly int MapZ;
    private int SelectedX = 2;
    private int SelectedY = 2;
    private int SelectedZ= 2;
    private StellarTile[,,] Grid;
    private Vector2 worldOrigin = new(300, 300);
    public const float TileZ = 15f;
    public const float TileH = 16f;
    public const float TileW = 32f;
    public const int MapSize = 10;
    public StellarMap(int xLen, int yLen, int zLen, Texture2D texture)
    {
        MapX = xLen;
        MapY = yLen;
        MapZ = zLen;
        Grid = new StellarTile[MapX, MapY, MapZ];
        for (int i = 0; i < MapX; i++)
        {
           for (int j = 0; j < MapY; j++)
            {
                for (int k = 0; k < MapZ; k++)
                {
                    Grid[i, j, k] = new StellarTile(i, j, k, texture);
                }
            }
        }
    }
    private int ClampIndex(int index, int maxVal)
    {
        if (index < 0) return 0; // Minimum index
        if (index >= maxVal) return maxVal - 1; // Maximum index
        return index;
    }
    public void Update(GameTime gameTime)
    {
        if (Core.Input.Mouse.IsButtonDown(MouseButton.Middle)){worldOrigin = Core.Input.Mouse.Position.ToVector2();}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Q)){SelectedZ = ClampIndex(SelectedZ - 1, MapZ);}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.E)){SelectedZ = ClampIndex(SelectedZ + 1, MapZ);}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.W)){SelectedY = ClampIndex(SelectedY + 1, MapY);}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.S)){SelectedY = ClampIndex(SelectedY - 1, MapY);}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.A)){SelectedX = ClampIndex(SelectedX - 1, MapX);}
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.D)){SelectedX = ClampIndex(SelectedX + 1, MapX);}
        
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        // 1. Queue all static terrain blocks
        for (int x = 0; x < MapX; x++)
        {
            for (int y = 0; y < MapY; y++)
            {
                for (int z = 0; z < MapZ; z++)
                {
                    if (x == SelectedX && y == SelectedY && z == SelectedZ)
                        Grid[x, y, z].Draw(spriteBatch, worldOrigin, Color.Green);
                    else if (IsoGridMath.CalculateLayerDepth(x, y, z) > IsoGridMath.CalculateLayerDepth(SelectedX, SelectedY, SelectedZ))
                        Grid[x, y, z].Draw(spriteBatch, worldOrigin, Color.White * .1f);
                    else
                        Grid[x, y, z].Draw(spriteBatch, worldOrigin, Color.White);
                }
            }
        }
    }
}