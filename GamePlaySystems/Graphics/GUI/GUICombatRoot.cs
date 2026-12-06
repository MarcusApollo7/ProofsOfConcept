using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class GUICombatRoot: GUIComponent
{
    internal GameMap Map;
    public GUICombatRoot(GUIComponent parent, Point position, Point dimensions): base(parent, position, dimensions)
    {

    }
    public override void Initialize()
    {
        base.Initialize();
    }
}
