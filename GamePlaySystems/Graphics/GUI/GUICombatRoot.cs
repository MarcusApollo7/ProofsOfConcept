using Microsoft.Xna.Framework;
using System.Diagnostics;
using System.IO;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.OverworldMap;
using static TheUnbornQueen.CoreSystems.Core;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class GUICombatRoot: GUIComponent
{
    public GUICombatRoot(GUIComponent parent, Point position, Vector2 scale): base(parent, position, scale)
    {
        Debug.WriteLine(Rectangle);
    }
    public override void Initialize()
    {
        AddChild(BaseGameMap.FromFile(Content, Path.Combine("Tilesets", "tilemap-walk-definition.xml"), this));
        base.Initialize();
    }
}
