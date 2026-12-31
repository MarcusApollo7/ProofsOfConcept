using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.Character.Items;
using TheUnbornQueen.GamePlaySystems.Combat;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

/// <summary>
/// Represents a tile-map scene with a tactical HUD, character details, and turn-based combat controls.
/// </summary>
/// <param name="tileMapXML">The path to the tile map XML file.</param>
/// <param name="textureAtlasXML">The path to the texture atlas XML file.</param>
/// <param name="xDimMap">The horizontal scale of map sprites.</param>
/// <param name="yDimMap">The vertical scale of map sprites.</param>
public class MapScene(string tileMapXML, string textureAtlasXML, float xDimMap, float yDimMap): SceneComponent()
{
    private Vector2 SpriteScale = new(xDimMap, yDimMap);
    protected BaseGameMap Map;
    private readonly SceneThemeCombat _theme = new();
    protected readonly TurnManager _turnManager = new();
    private CombatActionController _combatActions;
    public sealed class SceneInformation(SelectionManager selection)
    {
        private readonly SelectionManager Selection = selection;
        public readonly List<BaseCharacter> Characters = [];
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
            character.CanEndMoveAt = (x, y) => !Characters.Any(other =>
                other.IsAlive &&
                !ReferenceEquals(other, character) &&
                other.Location.X == x &&
                other.Location.Y == y);
        }
        public void Update(GameTime gameTime)
        {
            foreach (BaseCharacter character in Characters)
            {
                if (character.IsAlive && character.Sprite.OnSelect())
                {
                    character.RefreshReachableTiles();
                    Selection.Select(character);
                }
            }
        }
    }
    public SceneInformation SceneInfo;
    /// <summary>
    /// Initializes the map scene, characters, UI containers, selection details, and dialogue display.
    /// </summary>
    public override void Initialize()
    {
        LoadFonts();
        // Create SceneInfo
        SceneInfo = new(Selection);

        BackgroundColor = Color.White;
        // Load Map
        Map = BaseGameMap.FromFile(Content, tileMapXML, SpriteScale);
        AddChild(Map);
        SceneManager.InitializePathfinder(Map);
        
        // Load Atals
        Atlas = TextureAtlas.FromFile(Content, textureAtlasXML);
        
        // Load Scene Characters
        AttackCatalog attackCatalog = AttackCatalog.Load(Content, "attacks.json");
        WeaponCatalog weaponCatalog = WeaponCatalog.Load(Content, "weapons.json", attackCatalog);
        CharacterCatalog characterCatalog = CharacterCatalog.Load(Content, "characters.json", Atlas, weaponCatalog);
        foreach (BaseCharacter character in characterCatalog.Characters)
            SceneInfo.Add(character);
        _turnManager.Start(SceneInfo.Characters);
        _combatActions = new(_turnManager, SceneInfo.Characters);
        foreach (BaseCharacter character in SceneInfo.Characters)
            character.CanAcceptPlayerInput = () => _turnManager.CanPlayerMove(character);

        _theme.Initialize(this, Map, HeadingFont, BodyFont);
        _theme.ConfigureCombat(Map, _turnManager, _combatActions, Selection, SceneInfo.Characters);
        Selection.SelectionChanged += data => _theme.UpdateSelectionData(data);
        _theme.UpdateTurnStatus();
        base.Initialize();
    }
    /// <summary>
    /// Updates the base GUIComponent, updates sceneInfo, and the base SceneComponent.Selection Manager
    /// </summary>
    /// <param name="gameTime"></param>
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        SceneInfo?.Update(gameTime);
        Selection.UpdateSelectedItem();
        if (Selection.SelectedItem is BaseCharacter selectedCharacter && !selectedCharacter.IsAlive)
            Selection.Select(null);
        _combatActions.UpdatePreview(Selection.SelectedItem as BaseCharacter);
        SceneManager._inputHandler.Update(gameTime, Selection.SelectedItem);

        _turnManager.Update(gameTime);
        _theme.UpdateTurnStatus();
        _theme.UpdateTileHighlight();
    }

    public override void ResizeGUI()
    {
        base.ResizeGUI();
        _theme?.Resize(Map);
    }

    /// <summary>
    /// Draws the map scene and highlights tiles reachable by the selected character.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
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
