using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Graphics;

namespace TheUnbornQueen.CoreSystems.OverworldMap;

public enum CameraZoomDirection
{
    ZoomIn,
    ZoomOut
}

public class BaseGameMap: GUIComponent
{
    private static BaseGameMap s_instance;

    /// <summary>
    /// Gets the map instance created by the first call to <see cref="FromFile"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The map has not been loaded yet.</exception>
    public static BaseGameMap Instance => s_instance ?? throw new InvalidOperationException("BaseGameMap has not been loaded. Call FromFile first.");

    /// <summary>
    /// Nested struct that stores data about Map tiles
    /// </summary>
    /// <param name="map">The enclosing map</param>
    /// <param name="tilesetindex">The index of the tile in question</param>
    /// <param name="X">The x position of the tile on the grid</param>
    /// <param name="Y">The y position of the tile on the grid</param>
    /// <remarks>(0, 0) is the top left and x increases to the right of the while y increase down the screen</remarks>
    public struct GameTile(BaseGameMap map, int X, int Y)
    {
        public int XPos = X;
        public int YPos = Y;
        public int TilesetIndex;
        public readonly Rectangle Rectangle => new(
            new Point((int)(XPos * map.TileWidth), (int)(YPos * map.TileHeight)) + map.Rectangle.Location,
            new Point((int)map.TileWidth, (int)map.TileHeight));
        public readonly bool Hovered => Rectangle.Contains(Core.Input.Mouse.Position);
    }
    private readonly Tileset _tileset;
    private readonly GameTile[] _tiles;
    private readonly Dictionary<int, bool> _walkable = [];
    /// <summary>
    /// Represents a camera for viewing and interacting with an overworld map.
    /// </summary>
    public class MapCamera(int xdim, int ydim)
    {
        internal int XDim = xdim;
        internal int YDim = ydim;
        Point CameraTopLeft = new(0, 0);
        Rectangle CameraArea {
            get
            {
                return new(CameraTopLeft, new(XDim, YDim));
            } 
        }
        public void MoveCamera(int xtile, int ytile)
        {
            CameraTopLeft.X = xtile;
            CameraTopLeft.Y = ytile;
        }
        public bool IsSeenByCamera(int x, int y)
        {
            if (CameraArea.Contains(x, y))
                return true;
            else
                return false;
        }
        public void ZoomCamera(CameraZoomDirection direction)
        {
            if (direction == CameraZoomDirection.ZoomIn)
            {
                XDim -= 1;
                YDim -= 1;
            }
            else if (direction == CameraZoomDirection.ZoomOut)
            {
                XDim += 1;
                YDim += 1;
            }
            else
            {
                return;
            }
        }
    }
    public MapCamera Camera;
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
    public Vector2 Scale => new(
                    Rectangle.Width / ((float)Columns * _tileset.TileWidth),
                    Rectangle.Height / ((float)Rows * _tileset.TileHeight));
    /// <summary>
    /// Gets the width, in pixels, each tile is drawn at.
    /// </summary>
    public float TileWidth => _tileset.TileWidth * Scale.X;
    /// <summary>
    /// Gets the height, in pixels, each tile is drawn at.
    /// </summary>
    public float TileHeight => _tileset.TileHeight * Scale.Y;

    private BaseGameMap(Tileset tileset, int columns, int rows, float xscale, float yscale) : base(0, 0, xscale, yscale)
    {
        _tileset = tileset;
        Columns = columns;
        Rows = rows;
        Count = columns * rows;
        _tiles = new GameTile[Count];
        Camera = new(16, 9);
        Camera.MoveCamera(0, 0);
    }
    private void SetTilesetID(int index, int tilesetID)
    {
        _tiles[index].TilesetIndex = tilesetID;
    }
    /// <summary>
    /// Sets the tileset ID for the tile at the specified column and row.
    /// </summary>
    /// <param name="column">The zero-based column index of the tile.</param>
    /// <param name="row">The zero-based row index of the tile.</param>
    /// <param name="tilesetID">The tileset ID to assign to the tile.</param>
    public void SetTilesetID(int column, int row, int tilesetID)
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
    /// <returns>The singleton tilemap created by the first call to this method.</returns>
    public static BaseGameMap FromFile(ContentManager content, string filename, Vector2 MapScaleDims)
    {
        if (s_instance is not null)
        {
            return s_instance;
        }

        string filePath = Path.Combine(content.RootDirectory, Path.Combine("Tilesets", filename));
        using Stream stream = TitleContainer.OpenStream(filePath);
        using XmlReader reader = XmlReader.Create(stream);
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
        TextureRegion textureRegion = new(texture, x, y, width, height);

        // Create the tileset using the texture region
        Tileset tileset = new(textureRegion, tileWidth, tileHeight);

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
        BaseGameMap tilemap = new(tileset, columnCount, rows.Length, MapScaleDims.X, MapScaleDims.Y);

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
                tilemap._tiles[row * columnCount + column] = new GameTile(tilemap, column, row)
                {
                    TilesetIndex = tilesetIndex
                };
            }
        }
        foreach (var tile in root.Element("Tiles").Elements("Tile"))
        {
            int id = int.Parse(tile.Attribute("id").Value);
            bool walkable = bool.Parse(tile.Attribute("walkable").Value);
            tilemap._walkable[id] = walkable;
        }

        s_instance = tilemap;
        return s_instance;
    }
    /// <summary>
    /// Draws this tilemap using the given sprite batch.
    /// </summary>
    /// <param name="spriteBatch">The sprite batch used to draw this tilemap.</param>
    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin();

        for (int i = 0; i < Count; i++)
        {
            TextureRegion tile = _tileset.GetTile(_tiles[i].TilesetIndex);
            int x = i % Columns;
            int y = i / Columns;

            if (!Camera.IsSeenByCamera(x, y)) { continue; }

            Vector2 position = new(x * TileWidth, y * TileHeight);
            Color color = _tiles[i].Hovered ? Color.Green : Color.White;

            tile.Draw(spriteBatch, position, color, 0f, Vector2.Zero, Scale,
                SpriteEffects.None, GameGraphicsConstants.MapDepth);
        }

        spriteBatch.End();
    }
}
