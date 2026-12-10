using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Xna.Framework.Input;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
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
        private readonly List<BaseCharacter> Characters = [];
        private readonly List<ISelectable> Selectables = [];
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
        public void Add(object obj)
        {
            if (obj is BaseCharacter character)
            {
                Characters.Add(character);
                Selectables.Add(character);
            }
        }
    }
    public SceneInformation SceneInfo = new();
    private ISelectable _selectedItem;
    public ISelectable SelectedItem
    {
        get
        {
            return _selectedItem;
        }
        set
        {
            _selectedItem = value;
        }
    }
    public override void Initialize()
    {
        BackgroundColor = Color.White;
        Map = BaseGameMap.FromFile(Content, tileMapXML, SpriteScale);
        Debug.WriteLine($"Columns: {Map.Columns}, Rows: {Map.Rows}");
        AddChild(Map);
        Atlas = TextureAtlas.FromFile(Content, textureAtlasXML);
        BaseCharacter slime = new("Hero", Atlas.CreateSpriteComponent("slime-animation", Map));
        SceneInfo.Add(slime);
        SceneInfo.MoveCharacter("Hero", 4, 4);

        DisplayContainer = new(Color.LightGreen, 0.3f, 1f);
        AddChild(DisplayContainer);
        DisplayContainer.MoveToPositionRelativeToParent(.7f, 0f);
        DisplayContainer.AddChild(new Container(Color.White, 300, 300));
        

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
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Space))
        {
            Map.Camera.ZoomCamera(CameraZoomDirection.ZoomIn);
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
    public void OnItemSelected(ISelectable sender, SelectEventArgs e)
    {
        SelectedItem = sender;

    }
}
