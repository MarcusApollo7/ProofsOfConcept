using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.CoreSystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems;
using TheUnbornQueen.GamePlaySystems.Input;
using TheUnbornQueen.GamePlaySystems.OverworldMap;
using TheUnbornQueen.GamePlaySystems.Character;
using TheUnbornQueen.GamePlaySystems.Combat;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;

public sealed class SceneThemeCombat : SceneTheme
{
    public const float TopBarHeight = 0.1f;
    private const float AccentHeight = 0.07f;
    private const float BottomBarHeight = 0.2f;
    private const string EndTurnText = "END";

    public Container TopBar { get; private set; }
    public Container HeaderAccent { get; private set; }
    public Container UnitPanel { get; private set; }
    public Container BottomBar { get; private set; }
    public TextBox TimeLabel { get; private set; }
    public TextBox UnitName { get; private set; }
    public TextBox UnitDetails { get; private set; }
    public TextBox ActionHint { get; private set; }
    public Button EndTurn { get; private set; }
    private BaseGameMap _map;
    private TurnManager _turnManager;
    private CombatActionController _combatActions;
    private SceneComponent.SelectionManager _selection;

    protected override void InitializeTheme(GUIComponent parent, BaseGameMap map, SpriteFont headingFont, SpriteFont bodyFont)
    {
        map.MoveToPositionRelativeToParent(0f, TopBarHeight);

        TopBar = new Container(new Color(28, 29, 36), 1f, TopBarHeight)
        {
            BackgroundOpacity = 0.96f
        };
        parent.AddChild(TopBar);
        TopBar.MoveToPositionRelativeToParent(0f, 0f);

        HeaderAccent = new Container(new Color(190, 155, 91), 1f, AccentHeight)
        {
            AlignmentToParentY = VerticalAlignment.Bottom
        };
        TopBar.AddChild(HeaderAccent);
        HeaderAccent.MoveToPositionRelativeToParent(0f, 1f);

        UnitPanel = new Container(new Color(33, 34, 41), 0.23f, 0.58f)
        {
            BackgroundOpacity = 0.94f,
            AlignmentToParentX = HorizontalAlignment.Right,
            AlignmentToParentY = VerticalAlignment.Center
        };
        parent.AddChild(UnitPanel);
        UnitPanel.MoveToPositionRelativeToParent(0.98f, 0.45f);

        BottomBar = new Container(new Color(28, 29, 36), 1f, BottomBarHeight)
        {
            BackgroundOpacity = 0.96f,
            AlignmentToParentY = VerticalAlignment.Bottom
        };
        parent.AddChild(BottomBar);
        BottomBar.MoveToPositionRelativeToParent(0f, 1f);

        TimeLabel = CreateHudLabel(TopBar, "WAITING FOR TURN", bodyFont, Color.White, 0.02f, 0.2f, 0.75f, 0.6f);
        UnitName = CreateHudLabel(UnitPanel, "NO UNIT SELECTED", headingFont, Color.Wheat, 0.06f, 0.06f, 0.88f, 0.2f);
        UnitDetails = CreateHudLabel(UnitPanel, "Select a unit to view its details.", bodyFont, Color.White, 0.06f, 0.29f, 0.88f, 0.65f);
        ActionHint = CreateHudLabel(
            BottomBar,
            "Click a unit to inspect | Click a blue tile to move | Space: preview/use attack | Q/E: rotate | Right-click: clear",
            bodyFont,
            Color.White,
            0.02f,
            0.12f,
            0.76f,
            0.76f);

        EndTurn = new Button(0, 0, EndTurnText, headingFont, 0.18f, 0.72f)
        {
            AlignmentToParentX = HorizontalAlignment.Right,
            AlignmentToParentY = VerticalAlignment.Center
        };
        BottomBar.AddChild(EndTurn);
        EndTurn.MoveToPositionRelativeToParent(0.97f, 0.5f);
    }

    public void ConfigureCombat(
        BaseGameMap map,
        TurnManager turnManager,
        CombatActionController combatActions,
        SceneComponent.SelectionManager selection,
        IEnumerable<BaseCharacter> characters)
    {
        _map = map;
        _turnManager = turnManager;
        _combatActions = combatActions;
        _selection = selection;

        foreach (BaseCharacter character in characters)
            character.MoveAccepted += OnCharacterMoveAccepted;

        SceneManager._inputHandler.ChangeState(new InputActive(OnAttackPressed));
        EndTurn.OnButtonAction = () =>
        {
            _combatActions.ClearAttackPreview();
            _turnManager.EndTurn();
            _selection.Select(null);
        };
    }

    private void OnCharacterMoveAccepted(BaseCharacter character)
    {
        _combatActions.ClearAttackPreview();
        if (ReferenceEquals(_selection.SelectedItem, character))
            _selection.Select(null);
    }

    private void OnAttackPressed(BaseCharacter attacker)
    {
        if (_combatActions.PressPrimaryAttack(attacker))
            _selection.Select(null);
    }

    public void UpdateTurnStatus()
    {
        BaseCharacter activeCharacter = _turnManager.ActiveCharacter;
        if (activeCharacter == null)
        {
            SetTimeStatus(_turnManager.IsCombatOver ? "COMBAT COMPLETE" : "WAITING FOR NEXT UNIT");
            return;
        }

        string teamLabel = activeCharacter.CombatTeam == TeamEnum.Party
            ? "PLAYER"
            : activeCharacter.CombatTeam.ToString().ToUpperInvariant();
        SetTimeStatus($"{teamLabel} TURN - {activeCharacter.Name}");
    }

    public void UpdateTileHighlight()
    {
        HashSet<Point> reachableTiles = [];
        if (_selection.SelectedItem is BaseCharacter character)
        {
            foreach (TileLocation tile in character.ReachableTiles)
                reachableTiles.Add(new Point(tile.X, tile.Y));
        }

        HashSet<Point> attackTiles = _combatActions.PendingAttackTiles.ToHashSet();
        UpdateTileHighlights(_map, reachableTiles, attackTiles);
    }

    public override void UpdateSelectionData(SelectionData data)
    {
        if (data is null)
        {
            SetSelection("NO UNIT SELECTED", "Select a unit to view its details.");
            return;
        }

        if (_selection.SelectedItem is BaseCharacter character)
        {
            SetSelection(
                data.Name,
                string.Join(
                    "\n",
                    new[]
                    {
                        character.Description,
                        $"Team: {character.CombatTeam}",
                        $"HP: {character.Health:0}",
                        $"Location: {character.Location.X}, {character.Location.Y}",
                        $"Movement: {(character.HasMovedThisTurn ? "Spent" : "Ready")}",
                        $"Attack: {(character.HasAttackedThisTurn ? "Used" : "Ready")}"
                    }.Where(line => !string.IsNullOrWhiteSpace(line))));
            return;
        }

        SetSelection(
            data.Name,
            string.Join(
                "\n",
                new[] { data.Description }
                    .Concat(data.OtherText)
                    .Where(line => !string.IsNullOrWhiteSpace(line))));
    }

    public override void SetTimeStatus(string status)
    {
        TimeLabel.Text = status;
    }

    public override void SetSelection(string unitName, string unitDetails)
    {
        UnitName.Text = unitName;
        UnitDetails.Text = unitDetails;
    }

}
