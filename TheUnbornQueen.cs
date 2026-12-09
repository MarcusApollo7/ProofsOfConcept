using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.GamePlaySystems;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;

namespace TheUnbornQueen;

public class TheUnbornQueen : Core
{
    static public readonly Vector2 MapScale = new(0.7f, 0.7f);
    public TheUnbornQueen() : base("The Unborn Queen", 1280, 720, false)
    {
        
    }
    protected override void Initialize()
    {
        base.Initialize();
        ChangeScene(new MainMenuScene());
    }
    protected override void LoadContent()
    {
        base.LoadContent();
    }
    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }
    protected override void Draw(GameTime gameTime)
    {
        base.Draw(gameTime);
    }
}
