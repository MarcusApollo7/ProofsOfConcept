using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Combat;
using TheUnbornQueen.GamePlaySystems.Graphics;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.CoreSystems.Graphics.ScreenElements;

public class PhantomElement: GUIComponent
{
    public TileLocation TileLocation {get; set; }
    public PhantomElement(CombatElement baseElement): base()
    {
        TileLocation = baseElement.TileLocation;
        Sprite.Color = Color.White * 0.5f;
        Sprite.LayerDepth = GameGraphicsConstants.PhantomDepth;
    }
    public void ResetScreenPosition()
    {
        LocalPosition = TileLocation.ToLocalScreenPosition();
    }
}