using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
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
    private SelectionData _selectedNodeData;
    public TradeGoodCatalog TradeGoods { get; private set; }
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
        Point EndTurnTextSize = DisplayFont.MeasureString(EndTurnText).ToPoint();
        EndTurn = new(0, 0, EndTurnText, DisplayFont, EndTurnTextSize.X, EndTurnTextSize.Y)
        {
            AlignmentToParentX = HorizontalAlignment.Right,
            AlignmentToParentY = VerticalAlignment.Bottom,
            OnButtonAction = () => {
                EconomicWorld.Tick();
                Selection.Select(null);
            }
        };
        AddChild(EndTurn);
        UpdateCamera();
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
        _cameraDistance -= mouse.ScrollWheelDelta * MouseZoomSensitivity;

        _cameraPitch = MathHelper.Clamp(_cameraPitch, -1.4f, 1.4f);
        _cameraDistance = MathHelper.Clamp(_cameraDistance, 5f, 40f);
        UpdateCamera();

        Viewport viewport = Core.GraphicsDevice.Viewport;
        int mapHeight = (int)(viewport.Height * MapHeightRatio);
        UpdateHoveredNode(Core.Input.Mouse.Position, new Viewport(0, 0, viewport.Width, mapHeight));
        if (_hoveredNode != null && Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
            Selection.Select(_hoveredNode);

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

        device.SetRenderTarget(null);
        device.Viewport = fullViewport;
        device.Clear(Color.CornflowerBlue);
        device.Viewport = mapViewport;
        device.Clear(ClearOptions.DepthBuffer, Color.Transparent, 1f, 0);
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        string highlightedNodeId = _hoveredNode?.Id ?? (Selection.SelectedItem as EconomicMap.EconNode)?.Id;
        _economicMap.Draw(device, _effect, highlightedNodeId);

        device.Viewport = fullViewport;
        DrawEconomicUi(fullViewport, mapHeight);
    }

    private void DrawEconomicUi(Viewport viewport, int mapHeight)
    {
        SpriteBatch spriteBatch = Core.SpriteBatch;
        int panelHeight = viewport.Height - mapHeight;
        Rectangle panelBounds = new(0, mapHeight, viewport.Width, panelHeight);
        int dividerX = (int)(viewport.Width * 0.68f);
        Rectangle dividerBounds = new(dividerX, mapHeight + 18, 2, panelHeight - 36);

        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
        spriteBatch.Draw(Core.WhiteRectangle, panelBounds, new Color(40, 35, 48));
        spriteBatch.Draw(Core.WhiteRectangle, new Rectangle(0, mapHeight, viewport.Width, 3), Color.Tan);
        spriteBatch.Draw(Core.WhiteRectangle, dividerBounds, new Color(105, 92, 82));

        spriteBatch.DrawString(DisplayFont, "ECONOMIC MAP", new Vector2(24, mapHeight + 16), Color.White);
        spriteBatch.DrawString(
            TextFont,
            $"{_economicMap.Nodes.Count} locations  |  {_economicMap.Connections.Count} trade routes  |  {TradeGoods.Goods.Count} trade goods",
            new Vector2(24, mapHeight + 82),
            Color.Wheat);
        spriteBatch.DrawString(
            TextFont,
            "Trade goods: Grain, Fruit, Meat, Iron, Copper, Tools, and more",
            new Vector2(24, mapHeight + 108),
            Color.White);
        spriteBatch.DrawString(
            TextFont,
            _hoveredNode == null ? "Point at a location to inspect it" : $"Location: {_hoveredNode.Name}",
            new Vector2(24, mapHeight + 134),
            Color.LightSkyBlue);
        spriteBatch.DrawString(
            TextFont,
            _selectedNodeData == null ? "Nothing selected" : $"Selected: {_selectedNodeData.Name}",
            new Vector2(24, mapHeight + 160),
            Color.Cyan);
        if (_selectedNodeData != null)
        {
            spriteBatch.DrawString(
                TextFont,
                string.Join("  |  ", _selectedNodeData.OtherText),
                new Vector2(24, mapHeight + 186),
                Color.White);
        }

        int controlsX = dividerX + 24;
        spriteBatch.DrawString(DisplayFont, "CAMERA", new Vector2(controlsX, mapHeight + 16), Color.White);
        spriteBatch.DrawString(
            TextFont,
            "Drag: orbit    Middle-drag: angle    Wheel: zoom\nWASD / Q,E: move view    Arrows: orbit",
            new Vector2(controlsX, mapHeight + 82),
            Color.Wheat);

        Rectangle endTurnBounds = EndTurn.Rectangle;
        spriteBatch.Draw(Core.WhiteRectangle, endTurnBounds, EndTurn.BackgroundColor);
        Vector2 endTurnTextSize = DisplayFont.MeasureString(EndTurnText);
        spriteBatch.DrawString(
            DisplayFont,
            EndTurnText,
            new Vector2(
                endTurnBounds.Center.X - endTurnTextSize.X / 2,
                endTurnBounds.Center.Y - endTurnTextSize.Y / 2),
            EndTurn.BackgroundColor == Color.Black ? Color.White : Color.Black);
        spriteBatch.End();
    }

    protected override void UpdateSelection(SelectionData data)
    {
        _selectedNodeData = data;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _effect?.Dispose();

        base.Dispose(disposing);
    }
}