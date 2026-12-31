using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;
using TheUnbornQueen.CoreSystems;
using TheUnbornQueen.CoreSystems.Graphics.Camera;
using TheUnbornQueen.CoreSystems.Graphics.GUI;
using TheUnbornQueen.CoreSystems.Graphics.Rendering;
using TheUnbornQueen.CoreSystems.Input;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Construction;
using TheUnbornQueen.GamePlaySystems.Starships.Interactions;
using TheUnbornQueen.GamePlaySystems.Starships.Rendering;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.UI;

public sealed class ShipConstructionScene : SceneComponent
{
    private readonly OrbitCamera3D _camera = new();

    private CameraController3D _cameraController;
    private ShipComponentPicker _componentPicker;
    private ComponentPlacementPreview? _placementPreview;
    private ComponentPreviewRenderer3D _previewRenderer;

    private ComponentInspector _inspector;
    private const int InspectorWidth = 500;

    private ComponentRegistry _registry;
    private ComponentCatalog _catalog;
    private ConstructionGrid3D _grid;
    private PlacementValidator _validator;
    private readonly FacePlacementCalculator _facePlacementCalculator = new();

    private StarshipObject _ship;
    private ShipBuilder _builder;

    private CubeRenderer _cubeRenderer;
    private LineRenderer3D _lineRenderer;
    private ConstructionGridRenderer3D _gridRenderer;
    private StarshipRenderer3D _shipRenderer;
    private ConstructionMode _constructionMode = ConstructionMode.Select;
    private KeyboardState _previousKeyboard;

    protected override DepthFormat RenderTargetDepthFormat =>
        DepthFormat.Depth24Stencil8;

    private Viewport GetConstructionViewport()
    {
        Viewport viewport = Core.GraphicsDevice.Viewport;

        int width = Math.Max(
            1,
            viewport.Width - InspectorWidth);

        int height = Math.Max(
            1,
            viewport.Height);

        return new Viewport(
            0,
            0,
            width,
            height);
    }

    public override void LoadContent()
    {
        base.LoadContent();
        _componentPicker = new ShipComponentPicker();
        BackgroundColor = new Color(12, 16, 25);

        // Camera
        _camera.Distance = 15f;
        _camera.Yaw = MathHelper.PiOver4;
        _camera.Pitch = 0.5f;

        _cameraController = new CameraController3D(_camera);
        _inspector = new ComponentInspector(this, HeadingFont!, BodyFont!);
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

        _registry.Register(new ComponentDefinition
        {
            ComponentID = "tank_basic",
            Name = "Basic Fuel Tank",
            Mass = 250f,
            GridSize = new GridPosition3D(2, 2, 2),
            RotationMode = RotationMode.NinetyDegrees
        });

        _catalog = new ComponentCatalog(
            this,
            _registry,
            HeadingFont!,
            BodyFont!);

        _catalog.ComponentSelected += OnCatalogComponentSelected;

        // Rendering
        _cubeRenderer = new CubeRenderer(Core.GraphicsDevice);
        _previewRenderer = new ComponentPreviewRenderer3D(_cubeRenderer)
        {
            Opacity = 0.35f,
            ValidColor = Color.LimeGreen,
            InvalidColor = Color.Red,
            ShowOutline = true
        };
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

        _constructionMode = ConstructionMode.Select;
        _placementPreview = null;
        _previousKeyboard = Keyboard.GetState();

        // Center camera on ship.
        _camera.Target = _ship.CenterOfMass;

        _camera.Update(Core.GraphicsDevice.Viewport);

        UpdateSidebarLayout();

        Selection.SelectionChanged += OnSelectionChanged;
    }

    public override void Update(GameTime gameTime)
    {
        Viewport constructionViewport = GetConstructionViewport();

        MouseInfo mouse = Core.Input.Mouse;
        KeyboardState keyboard = Keyboard.GetState();

        // 1. Update camera.
        _cameraController.Update(
            gameTime,
            keyboard,
            mouse,
            constructionViewport);

        // 2. Handle construction keyboard shortcuts.
        UpdateConstructionKeyboard(keyboard);

        // 3. Update the placement preview.
        if (_constructionMode == ConstructionMode.Place)
        {
            UpdatePlacementPreview(
                mouse.Position,
                constructionViewport);
        }

        // 4. Handle mouse clicks.
        if (constructionViewport.Bounds.Contains(mouse.Position) &&
            Core.Input.WasActionJustPressed(InputAction.PrimaryClick))
        {
            switch (_constructionMode)
            {
                case ConstructionMode.Select:
                    {
                        Ray ray = _camera.GetMouseRay(
                            mouse.Position,
                            constructionViewport);

                        ComponentFaceHit? hit = _componentPicker.PickFace(
                            ray,
                            _ship,
                            _grid);

                        if (hit.HasValue)
                        {
                            ComponentFaceHit face = hit.Value;

                            Debug.WriteLine(
                                $"Component: {face.Component.Definition.Name}");

                            Debug.WriteLine(
                                $"Hit Position: {face.Position}");

                            Debug.WriteLine(
                                $"Face Normal: {face.Normal}");

                            Debug.WriteLine(
                                $"Local Normal: {face.LocalNormal}");

                            Debug.WriteLine(
                                $"Distance: {face.Distance:F2}");

                            Selection.Select(face.Component);
                        }
                        else
                        {
                            Console.WriteLine("No component hit.");
                            Selection.Select(null);
                        }

                        break;
                    }

                case ConstructionMode.Place:
                    {
                        ConfirmPlacement();
                        break;
                    }
            }
        }

        // 5. Remember keyboard state for next frame.
        _previousKeyboard = keyboard;

        base.Update(gameTime);
    }

    protected override void DrawContent(SpriteBatch spriteBatch)
    {
        GraphicsDevice device = Core.GraphicsDevice;

        Viewport originalViewport = device.Viewport;

        Viewport constructionViewport =
            GetConstructionViewport();

        device.Viewport = constructionViewport;

        device.Clear(
            ClearOptions.DepthBuffer,
            Color.Transparent,
            1f,
            0);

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

        // Pass 4: Translucent preview
        _previewRenderer.DrawBody(
            _placementPreview,
            _grid,
            _camera);

        // Pass 5: Preview outline
        _previewRenderer.DrawOutline(
            _placementPreview,
            _grid,
            _camera);

        device.Viewport = originalViewport;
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
    public override void ResizeGUI()
    {
        base.ResizeGUI();

        UpdateSidebarLayout();
    }
    private void OnCatalogComponentSelected(
        ComponentDefinition definition)
    {
        BeginPlacement(definition.ComponentID);
    }

    private void BeginPlacement(string definitionId)
    {
        ComponentDefinition definition = _registry.Get(definitionId);

        _placementPreview = new ComponentPlacementPreview(definition);

        _placementPreview.Activate();

        _constructionMode = ConstructionMode.Place;

        // Clear the currently selected component.
        Selection.Select(null);
    }

    private void CancelPlacement()
    {
        _placementPreview?.Deactivate();

        _constructionMode = ConstructionMode.Select;
    }
    private void ConfirmPlacement()
    {
        if (_constructionMode != ConstructionMode.Place)
            return;

        if (_placementPreview is null ||
            !_placementPreview.IsActive ||
            !_placementPreview.HasPosition ||
            !_placementPreview.IsValid)
        {
            return;
        }

        try
        {
            StarshipComponent component = _builder.AddComponent(
                _placementPreview.Definition.ComponentID,
                _placementPreview.Placement);

            Console.WriteLine(
                $"Installed: {component.Definition.Name}");

            // Revalidate the preview because the ship has changed.
            _placementPreview.Validate(_builder);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(
                $"Placement failed: {ex.Message}");

            _placementPreview.Validate(_builder);
        }
    }

    private void UpdateConstructionKeyboard(KeyboardState keyboard)
    {
        bool JustPressed(Keys key) =>
            keyboard.IsKeyDown(key) &&
            _previousKeyboard.IsKeyUp(key);

        // Escape cancels placement.
        if (JustPressed(Keys.Escape))
        {
            CancelPlacement();
            return;
        }

        if (_constructionMode == ConstructionMode.Select &&
            JustPressed(Keys.Delete))
        {
            DeleteSelectedComponent();
            return;
        }

        // Handle component rotation.
        if (_constructionMode == ConstructionMode.Place &&
            _placementPreview is not null)
        {
            int direction =
                keyboard.IsKeyDown(Keys.LeftShift) ||
                keyboard.IsKeyDown(Keys.RightShift)
                    ? -1
                    : 1;

            RotationAxis? axis = null;

            if (JustPressed(Keys.X))
                axis = RotationAxis.X;
            else if (JustPressed(Keys.R))
                axis = RotationAxis.Y;
            else if (JustPressed(Keys.Z))
                axis = RotationAxis.Z;

            if (axis.HasValue)
            {
                _placementPreview.Rotate(
                    axis.Value,
                    direction,
                    _builder);

                PrintPreviewDiagnostics();
            }
        }
    }

    private void PrintPreviewDiagnostics()
    {
        if (_placementPreview is null)
            return;

        ComponentPlacement3D placement =
            _placementPreview.Placement;

        GridPosition3D size = placement.GetRotatedSize(
            _placementPreview.Definition);

        Console.WriteLine($"Rotation: {placement.Rotation}");
        Console.WriteLine($"Grid Position: {placement.GridPosition}");
        Console.WriteLine($"Rotated Size: {size}");
        Console.WriteLine($"Valid: {_placementPreview.IsValid}");
        Console.WriteLine($"Reason: {_placementPreview.Validation.Message}");
    }

    private void UpdatePlacementPreview(
        Point mousePosition,
        Viewport viewport)
    {
        if (_placementPreview is null ||
            !_placementPreview.IsActive)
        {
            return;
        }

        if (!viewport.Bounds.Contains(mousePosition))
        {
            _placementPreview.Hide();
            return;
        }

        Ray ray = _camera.GetMouseRay(
            mousePosition,
            viewport);

        // First try attaching to an existing component.
        ComponentFaceHit? hit = _componentPicker.PickFace(
            ray,
            _ship,
            _grid);

        if (hit.HasValue &&
            _facePlacementCalculator.TryCalculate(
                hit.Value,
                _placementPreview.Definition,
                _placementPreview.Placement,
                _grid,
                out ComponentPlacement3D facePlacement))
        {
            _placementPreview.UpdatePosition(
                facePlacement.GridPosition,
                _builder);

            return;
        }

        // Otherwise fall back to the horizontal construction plane.
        if (TryGetMouseGridPosition(
            mousePosition,
            viewport,
            out GridPosition3D gridPosition))
        {
            _placementPreview.UpdatePosition(
                gridPosition,
                _builder);
        }
        else
        {
            _placementPreview.Hide();
        }
    }

    private bool TryGetMouseGridPosition(
        Point mousePosition,
        Viewport viewport,
        out GridPosition3D gridPosition)
    {
        gridPosition = GridPosition3D.Zero;

        if (!viewport.Bounds.Contains(mousePosition))
            return false;

        // Horizontal construction plane at Y = 0.
        Plane constructionPlane = new Plane(
            Vector3.Up,
            0f);

        if (!_camera.TryGetPlanePoint(
            mousePosition,
            viewport,
            constructionPlane,
            out Vector3 worldPosition))
        {
            return false;
        }

        gridPosition = _grid.LocalToGrid(worldPosition);

        return true;
    }

    private void OnSelectionChanged(SelectionData? data)
    {
        // Update the inspector.
        _inspector.SetSelection(data);

        // Update the selected component highlight.
        StarshipComponent? component =
            Selection.SelectedItem as StarshipComponent;

        _shipRenderer.SelectedComponentId =
            component?.Id;
    }

    private void UpdateSidebarLayout()
    {
        Viewport viewport = Core.GraphicsDevice.Viewport;

        if (viewport.Width <= 0 || viewport.Height <= 0)
            return;

        int sidebarWidth = Math.Min(
            InspectorWidth,
            viewport.Width);

        int sidebarX = viewport.Width - sidebarWidth;

        int catalogHeight = (int)(viewport.Height * 0.4f);

        int inspectorHeight = viewport.Height - catalogHeight;

        _catalog.SetBounds(
            sidebarX,
            0,
            sidebarWidth,
            catalogHeight);

        _inspector.SetBounds(
            sidebarX,
            catalogHeight,
            sidebarWidth,
            inspectorHeight);
    }
    private void DeleteSelectedComponent()
    {
        if (_constructionMode != ConstructionMode.Select)
            return;

        if (Selection.SelectedItem is not StarshipComponent component)
            return;

        bool removed = _builder.RemoveComponent(component.Id);

        if (!removed)
        {
            Console.WriteLine(
                $"Failed to remove component: {component.Id}");

            return;
        }

        Console.WriteLine(
            $"Removed: {component.Definition.Name}");

        // Clear the inspector and rendering highlight.
        Selection.Select(null);
    }
}
