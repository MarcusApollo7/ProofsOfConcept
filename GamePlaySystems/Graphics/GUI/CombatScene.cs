using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using System.IO;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class CombatScene(int ScreenWidth, int ScreenHeight, string tileMapXML): SceneComponent(ScreenWidth, ScreenHeight)
{
    public override void Initialize()
    {
        base.Initialize();
        BaseGameMap.FromFile(Content, tileMapXML, this, new Vector2(0.7f, 0.7f));
        
    }
    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
    }
}
