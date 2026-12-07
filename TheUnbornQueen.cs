using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.GamePlaySystems;
using TheUnbornQueen.GamePlaySystems.Graphics.GUI;

namespace TheUnbornQueen
{
    public class TheUnbornQueen : Core
    {
        private GUICombatRoot CombatRoot;
        private SceneManager _sceneManager = new();
        public const int ScreenWidth = 1280;
        public const int ScreenHeight = 720;
        protected Vector2 Scale;
        public TheUnbornQueen() : base("The Unborn Queen", ScreenWidth, ScreenHeight, false)
        {
            
        }

        protected override void Initialize()
        {
            _sceneManager.Initialize(new());
            base.Initialize();
        }

        protected override void LoadContent()
        {

            CombatRoot = new(null, Point.Zero, new Vector2(.7f, .7f));
            CombatRoot.Initialize();
        }

        protected override void Update(GameTime gameTime)
        {

            CombatRoot.Update(gameTime);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            base.Draw(gameTime);
            SpriteBatch.Begin();

            CombatRoot.Draw(SpriteBatch);

            SpriteBatch.End();
        }
    }
}
