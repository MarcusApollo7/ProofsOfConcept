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
using TheUnbornQueen.GamePlaySystems.Character.Items;
using TheUnbornQueen.GamePlaySystems.Combat;
using TheUnbornQueen.GamePlaySystems.Input;
using TheUnbornQueen.GamePlaySystems.OverworldMap;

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
    private Button EndTurn;
    private string EndTurnText = "END TURN";
    private SpriteFont TextFont;
    private readonly TurnManager _turnManager = new();
    private BaseCharacter? _pendingAttacker;
    private Attack? _pendingAttack;
    private Point _pendingAttackerLocation;
    private CharacterDirection _pendingAttackerFacing;
    private readonly List<Point> _pendingAttackTiles = [];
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
                !ReferenceEquals(other, character) &&
                other.Location.X == x &&
                other.Location.Y == y);
        }
        public void Update(GameTime gameTime)
        {
            foreach (BaseCharacter character in Characters)
            {
                if (character.Sprite.OnSelect())
                {
                    character.RefreshReachableTiles();
                    Selection.Select(character);
                }
            }
        }
    }
    public SceneInformation SceneInfo;
    private void OnCharacterMoveAccepted(BaseCharacter character)
    {
        ClearAttackPreview();
        if (ReferenceEquals(Selection.SelectedItem, character))
            Selection.Select(null);
    }
    private void OnAttackPressed(BaseCharacter attacker)
    {
        if (!_turnManager.CanPlayerMove(attacker) || !attacker.IsAlive || attacker.IsMoving || attacker.HasAttackedThisTurn)
        {
            ClearAttackPreview();
            return;
        }

        if (ReferenceEquals(_pendingAttacker, attacker) && _pendingAttack != null)
        {
            bool usedAttack = CombatResolver.TryUseAttack(attacker, _pendingAttack, SceneInfo.Characters);
            ClearAttackPreview();
            if (usedAttack)
                Selection.Select(null);
            return;
        }

        ClearAttackPreview();
        Attack? attack = attacker.GetPrimaryAttack();
        if (attack == null)
            return;

        List<Point> attackTiles = CombatResolver.GetAttackTiles(attacker, attack);
        if (attackTiles.Count == 0)
            return;

        _pendingAttacker = attacker;
        _pendingAttack = attack;
        _pendingAttackerLocation = attacker.Location;
        _pendingAttackerFacing = attacker.Facing;
        _pendingAttackTiles.AddRange(attackTiles.Distinct());
    }
    private void ClearAttackPreview()
    {
        _pendingAttacker = null;
        _pendingAttack = null;
        _pendingAttackTiles.Clear();
    }
    /// <summary>
    /// Initializes the map scene, characters, UI containers, selection details, and dialogue display.
    /// </summary>
    public override void Initialize()
    {
        // Create SceneInfo
        SceneInfo = new(Selection);

        // Set scene BackgroundColor and DisplayFont
        BackgroundColor = Color.White;
        DisplayFont = Content.Load<SpriteFont>("Fonts/Roboto-Regular");
        TextFont = Content.Load<SpriteFont>("Fonts/Roboto-Small");
        // Load Map
        Map = BaseGameMap.FromFile(Content, tileMapXML, SpriteScale);
        AddChild(Map);
        SceneManager.InitializePathfinder(Map);
        
        // Load Atals
        Atlas = TextureAtlas.FromFile(Content, textureAtlasXML);
        
        // Create Scene Characters
        BaseCharacter slime = new("Hero", "bat-animation", Atlas);
        BaseCharacter slime2 = new("Hero2", "slime-animation", Atlas, TeamEnum.Enemy);

        var basicStrike = new Attack("Basic Strike", "A Basic Strike", ActionEffect.physical, 10f, new Dictionary<Point, float>
        {
            [new Point(0, -1)] = 1f
        });
        Weapon sword = new("sword", [basicStrike]);
        slime.Equip(sword, EquipableLocation.Right_Hand);

        SceneInfo.Add(slime);
        SceneInfo.Add(slime2);
        SceneInfo.MoveCharacter("Hero", 4, 4);
        SceneInfo.MoveCharacter("Hero2", 4, 3);
        _turnManager.Start(SceneInfo.Characters);
        SceneManager._inputHandler.ChangeState(new InputActive(OnAttackPressed));
        foreach (BaseCharacter character in SceneInfo.Characters)
        {
            character.CanAcceptPlayerInput =
                () => _turnManager.CanPlayerMove(character);
            character.MoveAccepted += OnCharacterMoveAccepted;
        }

        // Create containers
        DisplayContainer = new(Color.LightGreen, 0.3f, 1f);
        AddChild(DisplayContainer);
        DisplayContainer.MoveToPositionRelativeToParent(.7f, 0f);
        Container detailsContainer = new(Color.White, 300, 300)
        {
            AlignmentToParentX = HorizontalAlignment.Center
        };
        DisplayContainer.AddChild(detailsContainer);

        SelectionDetailsText = new(12, 12, "Nothing selected", TextFont, 276, 276)
        {
            BackgroundOpacity = 0f,
            TextColor = Color.Black,
            TextAlignment = HorizontalAlignment.Center
        };
        detailsContainer.AddChild(SelectionDetailsText);

        Selection.SelectionChanged += UpdateSelection;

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
        Point EndTurnTextSize = DisplayFont.MeasureString(EndTurnText).ToPoint();
        EndTurn = new(0, 0, EndTurnText, DisplayFont, EndTurnTextSize.X, EndTurnTextSize.Y)
        {
            OnButtonAction = () => {
                ClearAttackPreview();
                _turnManager.EndTurn();
                Selection.Select(null);
            }
        };
        DialougeContainer.AddChild(EndTurn);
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
        if (_pendingAttacker != null &&
            (!ReferenceEquals(Selection.SelectedItem, _pendingAttacker) ||
             !_turnManager.CanPlayerMove(_pendingAttacker) ||
             _pendingAttacker.IsMoving ||
             _pendingAttacker.Location != _pendingAttackerLocation ||
             _pendingAttacker.Facing != _pendingAttackerFacing))
        {
            ClearAttackPreview();
        }
        SceneManager._inputHandler.Update(gameTime, Selection.SelectedItem);

        _turnManager.Update(gameTime);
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

        if (Selection.SelectedItem is BaseCharacter character)
        {
            foreach (TileLocation tile in character.ReachableTiles)
            {
                var tileBounds = new Rectangle(
                    Map.Rectangle.Left + (int)(tile.X * Map.TileWidth),
                    Map.Rectangle.Top + (int)(tile.Y * Map.TileHeight),
                    (int)Map.TileWidth,
                    (int)Map.TileHeight);

                Core.SpriteBatch.Draw(
                    Core.WhiteRectangle,
                    tileBounds,
                    Color.CornflowerBlue * 0.35f);
            }
        }

        foreach (Point tile in _pendingAttackTiles)
        {
            var tileBounds = new Rectangle(
                Map.Rectangle.Left + (int)(tile.X * Map.TileWidth),
                Map.Rectangle.Top + (int)(tile.Y * Map.TileHeight),
                (int)Map.TileWidth,
                (int)Map.TileHeight);

            Core.SpriteBatch.Draw(
                Core.WhiteRectangle,
                tileBounds,
                Color.Red * 0.5f);
        }

        Core.SpriteBatch.End();
    }
    /// <summary>
    /// Updates the selection details text from the supplied selection data.
    /// </summary>
    /// <remarks>When no selection is supplied, the text displays "Nothing selected". Otherwise, the name,
    /// description, and non-empty additional text are joined with newline characters.</remarks>
    /// <param name="data">The selection data to display, or <see langword="null"/> when no selection exists.</param>
    protected override void UpdateSelection(SelectionData data)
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
