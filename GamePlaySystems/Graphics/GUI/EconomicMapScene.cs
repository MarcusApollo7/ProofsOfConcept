using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Economy;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public sealed class EconomicMapScene : SceneComponent
{
    private const float MapHeightRatio = 0.7f;
    private BasicEffect _effect;
    protected override DepthFormat RenderTargetDepthFormat => DepthFormat.Depth24Stencil8;
    private OrbitCamera3D _camera = new();
    private CameraController3D _cameraController;
    public EconomicWorld EconomicWorld;
    private EconomicMap _economicMap;
    private EconomicMap.EconNode _hoveredNode;
    public TradeGoodCatalog TradeGoods { get; private set; }
    private Container _economicPanel;
    private Container _panelAccent;
    private Container _panelDivider;
    private TextBox _tradeOrdersTitle;
    private TextBox _focusedLocationText;
    private TextBox _tradeOrdersLegend;
    private TextBox _goodsTitle;
    private ScrollableTable _goodsTable;
    private ScrollableTable _tradeOrderTable;
    private string _displayedTradeOrderNodeId;
    private Button EndTurn;
    private string EndTurnText = "END TURN";
    private Texture2D _mapBackground;

    public override void LoadContent()
    {
        base.LoadContent();
        BackgroundColor = Color.DarkBlue;
        Selection.SelectionChanged += UpdateSelection;
        TradeGoods = TradeGoodCatalog.Load(Content, "TradeGoods.json");
        _economicMap = EconomicMap.Load(Content, "EconNodes.json", "EconConnections.json");
        _mapBackground = Content.Load<Texture2D>("Images/SpaceBackground");
        EconomicWorld = new(_economicMap);
        EconomicWorld.LoadContent(Content, TradeGoods);
        _effect = new BasicEffect(Core.GraphicsDevice)
        {
            VertexColorEnabled = true
        };
        _cameraController = new CameraController3D(_camera)
        {
            CameraSpeed = 1.5f,
            PanSpeed = 5f,
            ZoomSpeed = 8f,
            MouseZoomSensitivity = 0.01f,
            RightDragThreshold = 4f
        };
        Viewport viewport = Core.GraphicsDevice.Viewport;
        _economicPanel = new Container(new Color(40, 35, 48), viewport.Width, Math.Max(1, viewport.Height - (int)(viewport.Height * MapHeightRatio)));
        _panelAccent = new Container(Color.Tan, viewport.Width, 3);
        _panelDivider = new Container(new Color(105, 92, 82), 2, 1);
        AddChild(_economicPanel);
        AddChild(_panelAccent);
        AddChild(_panelDivider);

        _tradeOrdersTitle = CreateLabel("LOCATION TRADE ORDERS", HeadingFont);
        _focusedLocationText = CreateLabel("Hover over or select a location to inspect its orders", BodyFont);
        _tradeOrdersLegend = CreateLabel("SELL = surplus    BUY = unmet target stock", BodyFont);
        _tradeOrdersLegend.TextColor = Color.Wheat;
        _goodsTitle = CreateLabel("GOODS & BASE PRICES", HeadingFont);
        AddChild(_tradeOrdersTitle);
        AddChild(_focusedLocationText);
        AddChild(_tradeOrdersLegend);
        AddChild(_goodsTitle);

        Point endTurnTextSize = HeadingFont.MeasureString(EndTurnText).ToPoint();
        EndTurn = new(0, 0, EndTurnText, HeadingFont, endTurnTextSize.X + 24, endTurnTextSize.Y + 12)
        {
            OnButtonAction = () => {
                EconomicWorld.Tick();
                Selection.Select(null);
                RefreshTradeOrderTable(force: true);
            }
        };
        AddChild(EndTurn);

        _goodsTable = new ScrollableTable(
            0,
            0,
            1,
            1,
            BodyFont,
            new[] { "GOOD", "BASE PRICE" },
            TradeGoods.Goods
                .OrderBy(good => good.Type)
                .Select(good => new[]
                {
                    good.Type.ToString(),
                    good.BasePrice.ToString("0.##", CultureInfo.InvariantCulture)
                }))
        {
            BackgroundColor = new Color(40, 35, 48)
        };
        AddChild(_goodsTable);
        _tradeOrderTable = new ScrollableTable(
            0,
            0,
            1,
            1,
            BodyFont,
            new[] { "SIDE", "GOOD", "QUANTITY" },
            Array.Empty<string[]>())
        {
            BackgroundColor = new Color(40, 35, 48)
        };
        AddChild(_tradeOrderTable);
        UpdateEconomicPanelLayout(viewport);
        UpdateCamera();
    }

    public override void ResizeGUI()
    {
        base.ResizeGUI();

        if (_economicPanel != null)
            UpdateEconomicPanelLayout(Core.GraphicsDevice.Viewport);
        if (_effect != null)
            UpdateCamera();
    }

    private static TextBox CreateLabel(string text, SpriteFont font) => new(0, 0, text, font, 1, 1)
    {
        BackgroundOpacity = 0f
    };

    private void UpdateEconomicPanelLayout(Viewport viewport)
    {
        int mapHeight = (int)(viewport.Height * MapHeightRatio);
        int panelHeight = Math.Max(1, viewport.Height - mapHeight);
        int dividerX = (int)(viewport.Width * 0.68f);
        int leftWidth = Math.Max(1, dividerX - 48);
        int rightX = dividerX + 24;
        int rightWidth = Math.Max(1, viewport.Width - rightX - 24);
        int titleHeight = HeadingFont.LineSpacing + 8;
        int detailHeight = BodyFont.LineSpacing + 6;
        int tableY = mapHeight + 16 + titleHeight + detailHeight * 2 + 8;
        int tableHeight = Math.Max(1, viewport.Height - tableY - 16);

        _economicPanel.SetBounds(0, mapHeight, viewport.Width, panelHeight);
        _panelAccent.SetBounds(0, mapHeight, viewport.Width, 3);
        _panelDivider.SetBounds(dividerX, mapHeight + 18, 2, Math.Max(1, panelHeight - 36));
        _tradeOrdersTitle.SetBounds(24, mapHeight + 12, leftWidth, titleHeight);
        _focusedLocationText.SetBounds(24, mapHeight + 12 + titleHeight, leftWidth, detailHeight);
        _tradeOrdersLegend.SetBounds(24, mapHeight + 12 + titleHeight + detailHeight, leftWidth, detailHeight);
        _tradeOrderTable.SetBounds(24, tableY, leftWidth, tableHeight);
        _goodsTitle.SetBounds(rightX, mapHeight + 12, rightWidth, titleHeight);
        _goodsTable.SetBounds(rightX, mapHeight + 12 + titleHeight + 8, rightWidth, Math.Max(1, panelHeight - titleHeight - 36));

        int buttonWidth = EndTurn.Rectangle.Width;
        EndTurn.SetBounds(Math.Max(24, dividerX - buttonWidth - 24), mapHeight + 12, buttonWidth, EndTurn.Rectangle.Height);
    }

    public override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();

        float elapsed =
            (float)gameTime.ElapsedGameTime.TotalSeconds;

        Viewport viewport = Core.GraphicsDevice.Viewport;

        int mapHeight = Math.Max(
            1,
            (int)(viewport.Height * MapHeightRatio));

        Viewport mapViewport = new(
            0,
            0,
            viewport.Width,
            mapHeight);

        _cameraController.Update(
            gameTime,
            Keyboard.GetState(),
            Core.Input.Mouse,
            mapViewport);

        _effect.View = _camera.View;
        _effect.Projection = _camera.Projection;
        MouseInfo mouse = Core.Input.Mouse;
        if (mouse.IsButtonDown(MouseButton.Middle))
            _camera.ApplyTrackballDrag(
                mouse.PreviousState.Position,
                mouse.Position,
                new Viewport(0, 0, viewport.Width, mapHeight));

        if (mouse.Position.Y >= 0 && mouse.Position.Y < mapHeight)
            _camera.Zoom(-mouse.ScrollWheelDelta * _cameraController.MouseZoomSensitivity);
        UpdateCamera();

        UpdateHoveredNode(mouse.Position, mapViewport);
        if (_hoveredNode != null && Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
            Selection.Select(_hoveredNode);
        RefreshTradeOrderTable();

        base.Update(gameTime);
        Selection.SelectedItem?.HandleInput();
    }

    private void UpdateHoveredNode(Point mousePosition, Viewport mapViewport)
    {
        _hoveredNode = null;
        if (mousePosition.Y < mapViewport.Y || mousePosition.Y >= mapViewport.Y + mapViewport.Height ||
            mousePosition.X < mapViewport.X || mousePosition.X >= mapViewport.X + mapViewport.Width)
        {
            return;
        }

        const float hitRadius = 18f;
        float closestScreenDistanceSquared = hitRadius * hitRadius;
        float closestDepth = float.MaxValue;

        foreach (EconomicMap.EconNode node in _economicMap.Nodes)
        {
            Vector3 screenPosition = _camera.WorldToScreen(node.Position, mapViewport);
            if (screenPosition.Z < 0f || screenPosition.Z > 1f)
                continue;

            float dx = screenPosition.X - mousePosition.X;
            float dy = screenPosition.Y - mousePosition.Y;
            float distanceSquared = dx * dx + dy * dy;
            if (distanceSquared < closestScreenDistanceSquared ||
                (Math.Abs(distanceSquared - closestScreenDistanceSquared) < 0.001f && screenPosition.Z < closestDepth))
            {
                closestScreenDistanceSquared = distanceSquared;
                closestDepth = screenPosition.Z;
                _hoveredNode = node;
            }
        }
    }


    private void UpdateCamera()
    {
        Viewport viewport = Core.GraphicsDevice.Viewport;

        int mapHeight = Math.Max(
            1,
            (int)(viewport.Height * MapHeightRatio));

        Viewport mapViewport = new(
            0,
            0,
            viewport.Width,
            mapHeight);

        _camera.Update(mapViewport);

        _effect.View = _camera.View;
        _effect.Projection = _camera.Projection;
    }

    public override void Draw(GameTime gameTime)
    {
        RenderTarget2D sceneTarget = base.Draw(Core.SpriteBatch);
        GraphicsDevice device = Core.GraphicsDevice;
        device.SetRenderTarget(null);
        device.Clear(BackgroundColor);
        Core.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
        Core.SpriteBatch.Draw(sceneTarget, Rectangle, Color.White);
        Core.SpriteBatch.End();
    }

    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        GraphicsDevice device = Core.GraphicsDevice;
        Viewport fullViewport = device.Viewport;
        int mapHeight = (int)(fullViewport.Height * MapHeightRatio);
        Viewport mapViewport = new(0, 0, fullViewport.Width, mapHeight);

        device.Viewport = mapViewport;
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque);
        spriteBatch.Draw(
            _mapBackground,
            new Rectangle(0, 0, mapViewport.Width, mapViewport.Height),
            Color.White);
        spriteBatch.End();

        device.Clear(ClearOptions.DepthBuffer, Color.Transparent, 1f, 0);
        device.BlendState = BlendState.Opaque;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        string highlightedNodeId = _hoveredNode?.Id ?? (Selection.SelectedItem as EconomicMap.EconNode)?.Id;
        _economicMap.Draw(device, _effect, highlightedNodeId);
        device.Viewport = fullViewport;
    }

    private void RefreshTradeOrderTable(bool force = false)
    {
        EconomicMap.EconNode focusedNode = _hoveredNode ?? Selection.SelectedItem as EconomicMap.EconNode;
        string focusedLocation = focusedNode?.Name ?? "Hover over or select a location to inspect its orders";
        if (_focusedLocationText.Text != focusedLocation)
            _focusedLocationText.Text = focusedLocation;
        if (!force && string.Equals(_displayedTradeOrderNodeId, focusedNode?.Id, StringComparison.OrdinalIgnoreCase))
            return;

        _displayedTradeOrderNodeId = focusedNode?.Id;
        List<string[]> rows = [];
        if (focusedNode != null && EconomicWorld.TryGetSettlement(focusedNode.Id, out Settlement settlement))
        {
            List<(string Side, TradeOrder Order)> orders = [];
            orders.AddRange(settlement.SellSurplus().Select(order => ("SELL", order)));
            orders.AddRange(settlement.DemandGoods().Select(order => ("BUY", order)));
            rows.AddRange(orders
                .OrderBy(item => item.Order.Good.Type)
                .ThenBy(item => item.Side)
                .Select(item => new[]
                {
                    item.Side,
                    item.Order.Good.Type.ToString(),
                    item.Order.Quantity.ToString("0.##", CultureInfo.InvariantCulture)
                }));
        }

        if (rows.Count == 0)
            rows.Add(["-", "No active orders", "-"]);

        _tradeOrderTable.SetRows(rows);
    }

    protected override void UpdateSelection(SelectionData data)
    {
        RefreshTradeOrderTable();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _effect?.Dispose();

        base.Dispose(disposing);
    }
}