using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public class CombatScene(string tileMapXML, string textureAtlasXML, float xdim, float ydim): SceneComponent()
{
    public string SceneName;
    protected Vector2 SpriteScale = new(xdim, ydim);
    protected BaseGameMap Map;
    protected Container DisplayContainer;
    protected Container PotraitContainer;
    protected Container DialougeContainer;
    public record SceneInformation
    {
        public List<BaseCharacter> Characters = [];
        internal BaseCharacter CharacterByName(string characterName)
        {
            foreach(BaseCharacter c in Characters)
            {
                if (characterName == c.Name)
                {
                    return c;
                }
            }
            return null;
        }
        public void MoveCharacter(string characterName, int x, int y)
        {
            CharacterByName(characterName).MoveCharacter(x, y);
        }
    }
    public SceneInformation SceneInfo = new();
    public override void Initialize()
    {
        BackgroundColor = Color.White;
        Map = BaseGameMap.FromFile(Content, tileMapXML, this, SpriteScale);
        Atlas = TextureAtlas.FromFile(Content, textureAtlasXML);
        SceneInfo.Characters.Add(new("Hero", Atlas.CreateSpriteComponent("slime-animation", Map)));
        SceneInfo.MoveCharacter("Hero", 4, 4);

        DisplayContainer = new(Color.LightGreen, this, Point.Zero, new Vector2(0.3f, 1f));
        DisplayContainer.MoveToPositionRelativeToParent(.7f, 0f);

        PotraitContainer = new(Color.Black, DisplayContainer, Point.Zero, new Point(300, 375))
        {
            AlignmentToParentX = HorizontalAlignment.Center,
            AlignmentToParentY = VerticalAlignment.Bottom
        };

        DialougeContainer = new(Color.Tan, this, Point.Zero, new Vector2(0.7f, 0.3f))
        {
            AlignmentToParentY = VerticalAlignment.Bottom
        };
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        foreach (BaseCharacter character in SceneInfo.Characters)
        {
            if (character.OnSelect())
            {
                return;
            }
        }
    }
    public override void Draw(GameTime gameTime)
    {
        RenderTarget2D sceneTarget = base.Draw(Core.SpriteBatch);

        Core.GraphicsDevice.SetRenderTarget(null);
        Core.GraphicsDevice.Clear(BackgroundColor);
        Core.SpriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);
        Core.SpriteBatch.Draw(sceneTarget, Rectangle, Color.White);
        Core.SpriteBatch.End();
    }
}
