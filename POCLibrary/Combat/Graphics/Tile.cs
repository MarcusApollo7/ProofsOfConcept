using Microsoft.Xna.Framework;
using POCLibrary.Graphics;
using POCLibrary.Combat.Logic;
using POCLibrary.Combat.Graphics.Basics;

namespace POCLibrary.Combat.Graphics;

public class Tile: ScreenElement
{
    public TileLocation TileLocation {get; }
    public bool Walkable {get; }
    private bool _currentlyWalkable;
    public bool CurrentlyWalkable {get => _currentlyWalkable; set => _currentlyWalkable = value; }
    public Tile(TileLocation tileLocation, TextureRegion textureRegion, bool walkable): base(tileLocation.ToScreenPosition(), textureRegion)
    {
        Walkable = walkable;
        _currentlyWalkable = walkable;
        Sprite.LayerDepth = Constants.MapDepth;
        TileLocation = tileLocation;
    }
    public override void OnHover()
    {
        if (SpriteRectangle.Contains(Core.Input.Mouse.Position))
            Sprite.Color = Color.Green;
        else
            Sprite.Color = Color.White;
    }
}