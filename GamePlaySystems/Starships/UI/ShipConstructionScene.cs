using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.Rendering;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Interaction;
using TheUnbornQueen.GamePlaySystems.Starships.Rendering;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.UI;

public sealed class ShipConstructionScene : SceneComponent
{
    private readonly OrbitCamera3D _camera = new();

    private CameraController3D _cameraController;
    private ShipComponentPicker _componentPicker;

    private ComponentRegistry _registry;
    private ConstructionGrid3D _grid;
    private PlacementValidator _validator;

    private StarshipObject _ship;
    private ShipBuilder _builder;

    private CubeRenderer _cubeRenderer;
    private LineRenderer3D _lineRenderer;
    private ConstructionGridRenderer3D _gridRenderer;
    private StarshipRenderer3D _shipRenderer;

    protected override DepthFormat RenderTargetDepthFormat =>
        DepthFormat.Depth24Stencil8;

    public override void LoadContent()
    {
        base.LoadContent();
        Selection.SelectionChanged += OnSelectionChanged;
        _componentPicker = new ShipComponentPicker();
        BackgroundColor = new Color(12, 16, 25);

        // Camera
        _camera.Distance = 15f;
        _camera.Yaw = MathHelper.PiOver4;
        _camera.Pitch = 0.5f;

        _cameraController = new CameraController3D(_camera);

        // Component definitions
        _registry = new ComponentRegistry();

        _registry.Register(new ComponentDefinition
        {
            ComponentID = "hull_basic",
            Name = "Basic Hull",
            Mass = 1000f,
            GridSize = new GridPosition3D(3, 2, 3),
            RotationMode = RotationMode.NinetyDegrees
        });

        _registry.Register(new ComponentDefinition
        {
            ComponentID = "engine_basic",
            Name = "Basic Engine",
            Mass = 500f,
            GridSize = new GridPosition3D(1, 1, 2),
            RotationMode = RotationMode.NinetyDegrees
        });

        

        // Rendering
        _cubeRenderer = new CubeRenderer(Core.GraphicsDevice);
        _lineRenderer = new LineRenderer3D(Core.GraphicsDevice);
        _shipRenderer = new StarshipRenderer3D(_cubeRenderer);

        _grid = new ConstructionGrid3D(1f);
        _gridRenderer = new ConstructionGridRenderer3D(
            _lineRenderer)
                {
                    Radius = 20,
                    Height = -0.05f,
                    ShowAxes = true,
                    DepthTest = true
                };

        // Construction
        _validator = new PlacementValidator();

        _ship = new StarshipObject("Explorer");

        _builder = new ShipBuilder(
            _ship,
            _registry,
            _grid,
            _validator);

        _builder.AddComponent(
            "hull_basic",
            new ComponentPlacement3D(
                new GridPosition3D(0, 0, 0)));

        _builder.AddComponent(
            "engine_basic",
            new ComponentPlacement3D(
                new GridPosition3D(3, 0, 0)));

        // Center camera on ship.
        _camera.Target = _ship.CenterOfMass;

        _camera.Update(Core.GraphicsDevice.Viewport);
    }

    public override void Update(GameTime gameTime)
    {
        _cameraController.Update(
            gameTime,
            Keyboard.GetState(),
            Core.Input.Mouse,
            Core.GraphicsDevice.Viewport);
        MouseInfo mouse = Core.Input.Mouse;

        Viewport viewport = Core.GraphicsDevice.Viewport;

        if (viewport.Bounds.Contains(mouse.Position) &&
            Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
        {
            Ray ray = _camera.GetMouseRay(
                mouse.Position,
                viewport);

            StarshipComponent? component = _componentPicker.Pick(
                ray,
                _ship,
                _grid);

            Selection.Select(component);
        }
        base.Update(gameTime);
    }

    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        GraphicsDevice device = Core.GraphicsDevice;

        device.Clear(
            ClearOptions.DepthBuffer,
            Color.Transparent,
            1f,
            0);
        VertexPositionColor[] axes =
            {
                new(Vector3.Zero, Color.Red),
                new(new Vector3(5, 0, 0), Color.Red),

                new(Vector3.Zero, Color.Green),
                new(new Vector3(0, 5, 0), Color.Green),

                new(Vector3.Zero, Color.Blue),
                new(new Vector3(0, 0, 5), Color.Blue)
            };

        _lineRenderer.DrawLines(
            axes,
            _camera.View,
            _camera.Projection);

        device.BlendState = BlendState.Opaque;
        device.DepthStencilState = DepthStencilState.Default;
        device.RasterizerState = RasterizerState.CullNone;
        
        _shipRenderer.Draw(
            _ship,
            _builder,
            _grid,
            _camera);

        _gridRenderer.Draw(
            _grid,
            _camera);

    }

    public override void Draw(GameTime gameTime)
    {
        RenderTarget2D sceneTarget = base.Draw(Core.SpriteBatch);

        GraphicsDevice device = Core.GraphicsDevice;

        device.SetRenderTarget(null);
        device.Clear(BackgroundColor);

        Core.SpriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend);

        Core.SpriteBatch.Draw(
            sceneTarget,
            Rectangle,
            Color.White);

        Core.SpriteBatch.End();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _lineRenderer?.Dispose();
            _cubeRenderer?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void OnSelectionChanged(SelectionData? data)
    {
        StarshipComponent? component =
            Selection.SelectedItem as StarshipComponent;

        _shipRenderer.SelectedComponentId =
            component?.Id;
    }
}
