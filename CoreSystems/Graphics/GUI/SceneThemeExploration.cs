using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.CoreSystems.OverworldMap;

namespace TheUnbornQueen.CoreSystems.Graphics.GUI;


public sealed class SceneThemeExploration : SceneTheme
{
    public const float TopBarHeight = 0.1f;
    private const float AccentHeight = 0.07f;
    private const float BottomBarHeight = 0.2f;

    public Container TopBar { get; private set; }
    public Container HeaderAccent { get; private set; }
    public Container UnitPanel { get; private set; }
    public Container BottomBar { get; private set; }
    public TextBox TimeLabel { get; private set; }
    public TextBox UnitName { get; private set; }
    public TextBox UnitDetails { get; private set; }
    public Button EndTurn { get; private set; }

    protected override void InitializeTheme(GUIComponent parent, BaseGameMap map, SpriteFont headingFont, SpriteFont bodyFont)
    {
        map.MoveToPositionRelativeToParent(0f, TopBarHeight);

        TopBar = new Container(new Color(28, 29, 36), 1f, TopBarHeight)
        {
            BackgroundOpacity = 0.96f
        };
        parent.AddChild(TopBar);

        HeaderAccent = new Container(Color.Tan, 1f, AccentHeight)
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

        TimeLabel = CreateHudLabel(TopBar, "EXPLORATION", bodyFont, Color.White, 0.02f, 0.2f, 0.75f, 0.6f);
        UnitName = CreateHudLabel(UnitPanel, "NO UNIT SELECTED", headingFont, Color.Wheat, 0.06f, 0.06f, 0.88f, 0.2f);
        UnitDetails = CreateHudLabel(UnitPanel, "Select a location to view its details.", bodyFont, Color.White, 0.06f, 0.29f, 0.88f, 0.65f);

        EndTurn = new Button(0, 0, "CONTINUE", headingFont, 0.18f, 0.72f)
        {
            AlignmentToParentX = HorizontalAlignment.Right,
            AlignmentToParentY = VerticalAlignment.Center
        };
        BottomBar.AddChild(EndTurn);
        EndTurn.MoveToPositionRelativeToParent(0.97f, 0.5f);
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

    public override void UpdateSelectionData(SelectionData data)
    {
        if (data is null)
        {
            SetSelection("NO UNIT SELECTED", "Select a location to view its details.");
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
}
