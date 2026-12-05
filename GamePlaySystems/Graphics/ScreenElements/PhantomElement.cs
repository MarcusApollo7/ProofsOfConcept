using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Graphics.ScreenElements;

public class PhantomElement: ScreenElement
{
    public TileLocation TileLocation {get; set; }
    public PhantomElement(TileLocation tileLocation, string name, string atlasName): base(tileLocation.ToScreenPosition(), name, atlasName)
    {
        TileLocation = tileLocation;
        Sprite.Color = Color.White * 0.5f;
        Sprite.LayerDepth = GameGraphicsConstants.PhantomDepth;
    }
    public void ResetScreenPosition()
    {
        ScreenPosition = TileLocation.ToScreenPosition();
    }
}