using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Graphics;

namespace TheUnbornQueen.CoreSystems.OverworldMap;

public class BaseGameMap: GUIComponent
{
    /// <summary>
    /// Nested struct that stores data about Map tiles
    /// </summary>
    /// <param name="map">The enclosing map</param>
    /// <param name="tilesetindex">The index of the tile in question</param>
    /// <param name="X">The x position of the tile on the grid</param>
    /// <param name="Y">The y position of the tile on the grid</param>
    /// <remarks>(0, 0) is the top left and x increases to the right of the while y increase down the screen</remarks>
    public struct GameTile(BaseGameMap map, int tilesetindex, int X, int Y)
    {
        public int XPos = X;
        public int YPos = Y;
        public int TilesetIndex = tilesetindex;
        public Rectangle Rectangle = new(new Point((int)(X * map.TileWidth), (int)(Y * map.TileHeight)) + map.LocalPosition, new Point((int)map.TileWidth, (int)map.TileHeight));
        public bool Hovered => Rectangle.Contains(Core.Input.Mouse.Position);
    }
    private readonly Tileset _tileset;
    private readonly GameTile[] _tiles;
    private readonly Dictionary<int, bool> _walkable = [];
    /// <summary>
    /// Gets or sets the number of rows.
    /// </summary>
    public int Rows { get; set; }
    /// <summary>
    /// Gets or sets the number of columns.
    /// </summary>
    public int Columns { get; set; }
    /// <summary>
    /// Gets or sets the number of tiles
    /// </summary>
    public int Count { get; set; }
    private Vector2 Scale => ((Parent.Rectangle.Size / new Point(Columns, Rows)).ToVector2() / new Vector2(_tileset.TileWidth, _tileset.TileHeight) * SizeRelativetoParent);
    /// <summary>
    /// Gets the width, in pixels, each tile is drawn at.
    /// </summary>
    public float TileWidth => _tileset.TileWidth * Scale.X;
    /// <summary>
    /// Gets the height, in pixels, each tile is drawn at.
    /// </summary>
    public float TileHeight => _tileset.TileHeight * Scale.Y;

    public BaseGameMap(Tileset tileset, int columns, int rows, GUIComponent parent, Vector2 MapScaleFactor) : base(parent, Point.Zero, MapScaleFactor)
    {
        _tileset = tileset;
        Columns = columns;
        Rows = rows;
        Count = columns * rows;
        _tiles = new GameTile[Count];
    }
    private void SetTilesetID(int index, int tilesetID)
    {
        _tiles[index].TilesetIndex = tilesetID;
    }
    private void SetTilesetID(int column, int row, int tilesetID)
    {
        int index = row * Columns + column;
        SetTilesetID(index, tilesetID);
    }
    /// <summary>
    /// Gets the texture region of the tile from this tilemap at the specified index.
    /// </summary>
    /// <param name="index">The index of the tile in this tilemap.</param>
    /// <returns>The texture region of the tile from this tilemap at the specified index.</returns>
    public TextureRegion GetTileTexture(int index)
    {
        return _tileset.GetTile(_tiles[index].TilesetIndex);
    }
    /// <summary>
    /// Gets the texture region of the tile from this tilemap at the specified
    /// column and row.
    /// </summary>
    /// <param name="column">The column of the tile in this tilemap.</param>
    /// <param name="row">The row of the tile in this tilemap.</param>
    /// <returns>The texture region of the tile from this tilemap at the specified column and row.</returns>
    public TextureRegion GetTileTexture(int column, int row)
    {
        int index = row * Columns + column;
        return GetTileTexture(index);
    }
    /// <summary>
    /// Gets if the tile is walkable
    /// </summary>
    /// <param name="column"></param>
    /// <param name="row"></param>
    /// <returns></returns>
    public bool GetTileWalkable(int column, int row)
    {
        int index = row * Columns + column;
        return GetTileWalkable(index);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public bool GetTileWalkable(int index)
    {
        return _walkable[_tiles[index].TilesetIndex];
    }
    /// <summary>
    /// Creates a new tilemap based on a tilemap xml configuration file.
    /// </summary>
    /// <param name="content">The content manager used to load the texture for the tileset.</param>
    /// <param name="filename">The path to the xml file, relative to the content root directory.</param>
    /// <param name="parent">The parent GUIComponent</param>
    /// <param name="MapScaleDims">The Scale Factor the map should be draw in relative to the screen</param>
    /// <returns>The tilemap created by this method.</returns>
    public static BaseGameMap FromFile(ContentManager content, string filename, GUIComponent parent, Vector2 MapScaleDims)
    {
        string fn2 = Path.Combine("Tilesets", filename);
        string filePath = Path.Combine(content.RootDirectory, fn2);
        using (Stream stream = TitleContainer.OpenStream(filePath))
        {
            using (XmlReader reader = XmlReader.Create(stream))
            {
                XDocument doc = XDocument.Load(reader);
                XElement root = doc.Root;

                // The <Tileset> element contains the information about the tileset
                // used by the tilemap.
                //
                // Example
                // <Tileset region="0 0 100 100" tileWidth="10" tileHeight="10">contentPath</Tileset>
                //
                // The region attribute represents the x, y, width, and height
                // components of the boundary for the texture region within the
                // texture at the contentPath specified.
                //
                // the tileWidth and tileHeight attributes specify the width and
                // height of each tile in the tileset.
                //
                // the contentPath value is the contentPath to the texture to
                // load that contains the tileset
                XElement tilesetElement = root.Element("Tileset");

                string regionAttribute = tilesetElement.Attribute("region").Value;
                string[] split = regionAttribute.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                int x = int.Parse(split[0]);
                int y = int.Parse(split[1]);
                int width = int.Parse(split[2]);
                int height = int.Parse(split[3]);

                int tileWidth = int.Parse(tilesetElement.Attribute("tileWidth").Value);
                int tileHeight = int.Parse(tilesetElement.Attribute("tileHeight").Value);
                string contentPath = tilesetElement.Value;

                // Load the texture 2d at the content path
                Texture2D texture = content.Load<Texture2D>(contentPath);

                // Create the texture region from the texture
                TextureRegion textureRegion = new TextureRegion(texture, x, y, width, height);

                // Create the tileset using the texture region
                Tileset tileset = new Tileset(textureRegion, tileWidth, tileHeight);

                // The <Tiles> element contains lines of strings where each line
                // represents a row in the tilemap.  Each line is a space
                // separated string where each element represents a column in that
                // row.  The value of the column is the id of the tile in the
                // tileset to draw for that location.
                //
                // Example:
                // <Tiles>
                //      00 01 01 02
                //      03 04 04 05
                //      03 04 04 05
                //      06 07 07 08
                // </Tiles>
                XElement tilesElement = root.Element("Layout");

                // Split the value of the tiles data into rows by splitting on
                // the new line character
                string[] rows = tilesElement.Value.Trim().Split('\n', StringSplitOptions.RemoveEmptyEntries);

                // Split the value of the first row to determine the total number of columns
                int columnCount = rows[0].Split(" ", StringSplitOptions.RemoveEmptyEntries).Length;

                // Create the tilemap
                BaseGameMap tilemap = new(tileset, columnCount, rows.Length, parent, MapScaleDims);

                // Process each row
                for (int row = 0; row < rows.Length; row++)
                {
                    // Split the row into individual columns
                    string[] columns = rows[row].Trim().Split(" ", StringSplitOptions.RemoveEmptyEntries);

                    // Process each column of the current row
                    for (int column = 0; column < columnCount; column++)
                    {
                        // Get the tileset index for this location
                        int tilesetIndex = int.Parse(columns[column]);
                        // Add that region to the tilemap at the row and column location
                        tilemap._tiles[row * columnCount + column] = new GameTile(tilemap, tilesetIndex, column, row);
                    }
                }
                foreach (var tile in root.Element("Tiles").Elements("Tile"))
                {
                    int id = int.Parse(tile.Attribute("id").Value);
                    bool walkable = bool.Parse(tile.Attribute("walkable").Value);
                    tilemap._walkable[id] = walkable;
                }
                return tilemap;
            }
        }
    }
    /// <summary>
    /// Draws this tilemap using the given sprite batch.
    /// </summary>
    /// <param name="spriteBatch">The sprite batch used to draw this tilemap.</param>
    public override RenderTarget2D Draw(SpriteBatch spriteBatch)
    {
        GraphicsDevice.SetRenderTarget(RenderTarget);
        for (int i = 0; i < Count; i++)
        {
            TextureRegion tile = _tileset.GetTile(_tiles[i].TilesetIndex);

            int x = i % Columns;
            int y = i / Columns;
            Vector2 position = new Vector2(x * TileWidth, y * TileHeight) + LocalPosition.ToVector2();
            if (_tiles[i].Hovered == true)
                tile.Draw(spriteBatch, position, Color.Green, 0.0f, Vector2.Zero, Scale, SpriteEffects.None, GameGraphicsConstants.MapDepth);
            else
                tile.Draw(spriteBatch, position, Color.White, 0.0f, Vector2.Zero, Scale, SpriteEffects.None, GameGraphicsConstants.MapDepth);
        }
        GraphicsDevice.SetRenderTarget(null);
        return RenderTarget;
    }
}
