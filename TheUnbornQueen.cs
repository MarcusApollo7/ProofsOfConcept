using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.GamePlaySystems;

namespace TheUnbornQueen
{
    public class TheUnbornQueen : Core
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SceneManager _sceneManager;
        private const int ScreenWidth = 1280;
        private const int ScreenHeight = 720;
        internal const float MapScreenFraction = 0.7f;
        private const int MapTileSize = 20;
        internal const int MapColumns = 16;
        internal const int MapRows = 9;
        protected Vector2 Scale;
        public TheUnbornQueen() : base("The Unborn Queen", ScreenWidth, ScreenHeight, false)
        {
            Scale = GetMapScale(ScreenWidth, ScreenHeight);
        }

        protected override void Initialize()
        {
            _sceneManager = new();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _sceneManager.LoadContent();
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {


            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }

        private static Vector2 GetMapScale(int screenWidth, int screenHeight)
        {
            return new(
                screenWidth * MapScreenFraction / (MapTileSize * MapColumns),
                screenHeight * MapScreenFraction / (MapTileSize * MapRows));
        }
    }
}
