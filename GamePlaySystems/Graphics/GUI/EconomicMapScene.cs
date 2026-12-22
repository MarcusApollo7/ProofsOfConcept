using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.GUI.BasicGUIComponents;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Economy;

namespace TheUnbornQueen.GamePlaySystems.Graphics.GUI;

public sealed class EconomicMapScene : SceneComponent
{
    private BasicEffect _effect;
    private float _cameraYaw = 0.6f;
    private float _cameraPitch = 0.4f;
    private float _cameraDistance = 14f;
    private Vector3 _cameraTarget = Vector3.Zero;
    private const float CameraSpeed = 1.5f;
    private const float PanSpeed = 5f;
    private const float ZoomSpeed = 8f;
    private const float MouseOrbitSensitivity = 0.01f;
    private const float MouseZoomSensitivity = 0.01f;
    private const float MapHeightRatio = 0.7f;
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

    public override void LoadContent()
    {
        Selection.SelectionChanged += UpdateSelection;
        TradeGoods = TradeGoodCatalog.Load(Content, "TradeGoods.json");
        _economicMap = EconomicMap.Load(Content, "EconNodes.json", "EconConnections.json");
        EconomicWorld = new(_economicMap);
        EconomicWorld.LoadContent(Content, TradeGoods);
        DisplayFont = Content.Load<SpriteFont>("Fonts/Roboto-Regular");
        TextFont = Content.Load<SpriteFont>("Fonts/Roboto-Small");
        _effect = new BasicEffect(Core.GraphicsDevice)
        {
            VertexColorEnabled = true
        };
        Viewport viewport = Core.GraphicsDevice.Viewport;
        _economicPanel = new Container(new Color(40, 35, 48), viewport.Width, Math.Max(1, viewport.Height - (int)(viewport.Height * MapHeightRatio)));
        _panelAccent = new Container(Color.Tan, viewport.Width, 3);
        _panelDivider = new Container(new Color(105, 92, 82), 2, 1);
        AddChild(_economicPanel);
        AddChild(_panelAccent);
        AddChild(_panelDivider);

        _tradeOrdersTitle = CreateLabel("LOCATION TRADE ORDERS", DisplayFont);
        _focusedLocationText = CreateLabel("Hover over or select a location to inspect its orders", TextFont);
        _tradeOrdersLegend = CreateLabel("SELL = surplus    BUY = unmet target stock", TextFont);
        _tradeOrdersLegend.TextColor = Color.Wheat;
        _goodsTitle = CreateLabel("GOODS & BASE PRICES", DisplayFont);
        AddChild(_tradeOrdersTitle);
        AddChild(_focusedLocationText);
        AddChild(_tradeOrdersLegend);
        AddChild(_goodsTitle);

        Point EndTurnTextSize = DisplayFont.MeasureString(EndTurnText).ToPoint();
        EndTurn = new(0, 0, EndTurnText, DisplayFont, EndTurnTextSize.X + 24, EndTurnTextSize.Y + 12)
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
            TextFont,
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
            TextFont,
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
        int titleHeight = DisplayFont.LineSpacing + 8;
        int detailHeight = TextFont.LineSpacing + 6;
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
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;


        if (keyboard.IsKeyDown(Keys.Left)) _cameraYaw -= CameraSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.Right)) _cameraYaw += CameraSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.Up)) _cameraPitch += CameraSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.Down)) _cameraPitch -= CameraSpeed * elapsed;

        if (keyboard.IsKeyDown(Keys.A)) _cameraTarget.X -= PanSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.D)) _cameraTarget.X += PanSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.W)) _cameraTarget.Z -= PanSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.S)) _cameraTarget.Z += PanSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.Q)) _cameraTarget.Y -= PanSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.E)) _cameraTarget.Y += PanSpeed * elapsed;

        if (keyboard.IsKeyDown(Keys.OemPlus) || keyboard.IsKeyDown(Keys.Add))
            _cameraDistance -= ZoomSpeed * elapsed;
        if (keyboard.IsKeyDown(Keys.OemMinus) || keyboard.IsKeyDown(Keys.Subtract))
            _cameraDistance += ZoomSpeed * elapsed;

        MouseInfo mouse = Core.Input.Mouse;
        if (mouse.IsButtonDown(MouseButton.Left))
            _cameraYaw += mouse.XDelta * MouseOrbitSensitivity;
        if (mouse.IsButtonDown(MouseButton.Middle))
            _cameraPitch -= mouse.YDelta * MouseOrbitSensitivity;

        Viewport viewport = Core.GraphicsDevice.Viewport;
        int mapHeight = (int)(viewport.Height * MapHeightRatio);
        if (mouse.Position.Y >= 0 && mouse.Position.Y < mapHeight)
            _cameraDistance -= mouse.ScrollWheelDelta * MouseZoomSensitivity;

        _cameraPitch = MathHelper.Clamp(_cameraPitch, -1.4f, 1.4f);
        _cameraDistance = MathHelper.Clamp(_cameraDistance, 5f, 40f);
        UpdateCamera();

        UpdateHoveredNode(Core.Input.Mouse.Position, new Viewport(0, 0, viewport.Width, mapHeight));
        if (_hoveredNode != null && Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
            Selection.Select(_hoveredNode);
        RefreshTradeOrderTable();

        base.Update(gameTime);
        Selection.UpdateSelectedItem();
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
            Vector3 screenPosition = mapViewport.Project(
                node.Position,
                _effect.Projection,
                _effect.View,
                Matrix.Identity);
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
        Vector3 target = _cameraTarget;
        float horizontalDistance = _cameraDistance * (float)Math.Cos(_cameraPitch);
        var cameraPosition = target + new Vector3(
            horizontalDistance * (float)Math.Sin(_cameraYaw),
            _cameraDistance * (float)Math.Sin(_cameraPitch),
            horizontalDistance * (float)Math.Cos(_cameraYaw));

        _effect.View = Matrix.CreateLookAt(cameraPosition, target, Vector3.Up);
        float mapHeight = Core.GraphicsDevice.Viewport.Height * MapHeightRatio;
        float mapAspectRatio = Core.GraphicsDevice.Viewport.Width / mapHeight;
        _effect.Projection = Matrix.CreatePerspectiveFieldOfView(
            MathHelper.ToRadians(45),
            mapAspectRatio,
            0.1f,
            100f);
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice device = Core.GraphicsDevice;
        Viewport fullViewport = device.Viewport;
        int mapHeight = (int)(fullViewport.Height * MapHeightRatio);
        Viewport mapViewport = new(0, 0, fullViewport.Width, mapHeight);

        RenderTarget2D panelTarget = _economicPanel.Draw(Core.SpriteBatch);
        RenderTarget2D accentTarget = _panelAccent.Draw(Core.SpriteBatch);
        RenderTarget2D dividerTarget = _panelDivider.Draw(Core.SpriteBatch);
        RenderTarget2D tradeOrdersTitleTarget = _tradeOrdersTitle.Draw(Core.SpriteBatch);
        RenderTarget2D focusedLocationTarget = _focusedLocationText.Draw(Core.SpriteBatch);
        RenderTarget2D tradeOrdersLegendTarget = _tradeOrdersLegend.Draw(Core.SpriteBatch);
        RenderTarget2D goodsTitleTarget = _goodsTitle.Draw(Core.SpriteBatch);
        RenderTarget2D goodsTableTarget = _goodsTable.Draw(Core.SpriteBatch);
        RenderTarget2D tradeOrderTableTarget = _tradeOrderTable.Draw(Core.SpriteBatch);
        RenderTarget2D endTurnTarget = EndTurn.Draw(Core.SpriteBatch);

        device.SetRenderTarget(null);
        device.Viewport = fullViewport;
        device.Clear(Color.CornflowerBlue);
        device.Viewport = mapViewport;
        device.Clear(ClearOptions.DepthBuffer, Color.Transparent, 1f, 0);
        device.BlendState = BlendState.Opaque;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        string highlightedNodeId = _hoveredNode?.Id ?? (Selection.SelectedItem as EconomicMap.EconNode)?.Id;
        _economicMap.Draw(device, _effect, highlightedNodeId);

        device.Viewport = fullViewport;
        Core.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
        Core.SpriteBatch.Draw(panelTarget, _economicPanel.Rectangle, Color.White);
        Core.SpriteBatch.Draw(accentTarget, _panelAccent.Rectangle, Color.White);
        Core.SpriteBatch.Draw(dividerTarget, _panelDivider.Rectangle, Color.White);
        Core.SpriteBatch.Draw(tradeOrdersTitleTarget, _tradeOrdersTitle.Rectangle, Color.White);
        Core.SpriteBatch.Draw(focusedLocationTarget, _focusedLocationText.Rectangle, Color.White);
        Core.SpriteBatch.Draw(tradeOrdersLegendTarget, _tradeOrdersLegend.Rectangle, Color.White);
        Core.SpriteBatch.Draw(goodsTitleTarget, _goodsTitle.Rectangle, Color.White);
        Core.SpriteBatch.Draw(goodsTableTarget, _goodsTable.Rectangle, Color.White);
        Core.SpriteBatch.Draw(tradeOrderTableTarget, _tradeOrderTable.Rectangle, Color.White);
        Core.SpriteBatch.Draw(endTurnTarget, EndTurn.Rectangle, Color.White);
        Core.SpriteBatch.End();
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