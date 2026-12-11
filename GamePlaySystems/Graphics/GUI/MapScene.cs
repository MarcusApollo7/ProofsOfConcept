using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

/// <summary>
/// Represents a scene that displays a tile map, character selection details, portraits, and dialogue.
/// </summary>
/// <param name="tileMapXML">The path to the tile map XML file.</param>
/// <param name="textureAtlasXML">The path to the texture atlas XML file.</param>
/// <param name="xDimMap">The horizontal scale of map sprites.</param>
/// <param name="yDimMap">The vertical scale of map sprites.</param>
public class MapScene(string tileMapXML, string textureAtlasXML, float xDimMap, float yDimMap, string sceneName): SceneComponent()
{
    public string Name { get; } = sceneName;
    protected Vector2 SpriteScale = new(xDimMap, yDimMap);
    protected BaseGameMap Map;
    protected Container DisplayContainer;
    protected Container PotraitContainer;
    protected Container DialougeContainer;
    private TextBox SelectionDetailsText;

    public sealed class SceneInformation(SelectionManager selection)
    {
        private readonly SelectionManager Selection = selection;
        private readonly List<BaseCharacter> Characters = [];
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
            CharacterByName(characterName)?.MoveCharacter(x, y);
        }
        public void Add(BaseCharacter character)
        {
            Characters.Add(character);
        }
        public void Update()
        {
            foreach (BaseCharacter character in Characters)
            {
                if (character.Sprite.OnSelect())
                {
                    Selection.Select(character);
                    break;
                }
            }
        }
    }
    public SceneInformation SceneInfo;
    public override void Initialize()
    {
        SceneInfo = new(Selection);
        BackgroundColor = Color.White;
        DisplayFont = Content.Load<SpriteFont>("Fonts/Roboto-Regular");
        Map = BaseGameMap.FromFile(Content, tileMapXML, SpriteScale);
        AddChild(Map);
        Atlas = TextureAtlas.FromFile(Content, textureAtlasXML);
        BaseCharacter slime = new("Hero", Atlas.CreateSpriteComponent("slime-animation", Map));
        SceneInfo.Add(slime);
        SceneInfo.MoveCharacter("Hero", 4, 4);

        DisplayContainer = new(Color.LightGreen, 0.3f, 1f);
        AddChild(DisplayContainer);
        DisplayContainer.MoveToPositionRelativeToParent(.7f, 0f);
        Container detailsContainer = new(Color.White, 300, 300);
        DisplayContainer.AddChild(detailsContainer);
        SelectionDetailsText = new(12, 12, "Nothing selected", DisplayFont, 276, 276)
        {
            BackgroundOpacity = 0f,
            TextColor = Color.Black
        };
        detailsContainer.AddChild(SelectionDetailsText);
        Selection.SelectionChanged += UpdateSelectionPanel;

        PotraitContainer = new(Color.Black, 300, 375)
        {
            AlignmentToParentX = HorizontalAlignment.Center,
            AlignmentToParentY = VerticalAlignment.Bottom
        };
        DisplayContainer.AddChild(PotraitContainer);

        DialougeContainer = new(Color.Tan, 0.7f, 0.3f)
        {
            AlignmentToParentY = VerticalAlignment.Bottom
        };
        AddChild(DialougeContainer);
        base.Initialize();
    }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        SceneInfo?.Update();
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
    private void UpdateSelectionPanel(SelectionData data)
    {
        if (data is null)
        {
            SelectionDetailsText.Text = "Nothing selected";
            return;
        }

        SelectionDetailsText.Text = string.Join(
            "\n",
            new[] { data.Name, data.Description }
                .Concat(data.OtherText)
                .Where(line => !string.IsNullOrWhiteSpace(line)));
    }
}
