using Microsoft.Xna.Framework;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;
using TheUnbornQueen.GamePlaySystems.Starships.UI;

namespace TheUnbornQueen;

public class TheUnbornQueen : Core
{
    static public readonly Vector2 MapScale = new(0.7f, 0.7f);
    public TheUnbornQueen() : base("The Unborn Queen", 1920, 1080, false) // Other targeted display resolution is 1280 by 720
    {
        
    }
    protected override void Initialize()
    {
        base.Initialize();

        ChangeScene(new ShipConstructionScene());
        // ChangeScene(new MapScene("tilemap-walk-definition.xml", "atlas.xml", TheUnbornQueen.MapScale.X, TheUnbornQueen.MapScale.Y));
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
