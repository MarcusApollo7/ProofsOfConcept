using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.CoreSystems.Graphics.Camera;

public sealed class CameraController3D
{
    private readonly OrbitCamera3D _camera;

    public float CameraSpeed { get; set; } = 1.5f;
    public float PanSpeed { get; set; } = 5f;
    public float ZoomSpeed { get; set; } = 8f;

    public float MouseZoomSensitivity { get; set; } = 0.01f;

    public float RightDragThreshold { get; set; } = 4f;

    private bool _rightButtonPressedInViewport;
    private bool _rightDragMoved;

    private Point _rightPressPosition;

    public CameraController3D(OrbitCamera3D camera)
    {
        _camera = camera ??
            throw new ArgumentNullException(nameof(camera));
    }

    public void Update(
        GameTime gameTime,
        KeyboardState keyboard,
        MouseInfo mouse,
        Viewport viewport)
    {
        float elapsed =
            (float)gameTime.ElapsedGameTime.TotalSeconds;

        UpdateKeyboard(keyboard, elapsed);

        bool mouseInsideViewport = viewport.Bounds.Contains(mouse.Position);

        if (mouseInsideViewport)
        {
            UpdateMouseOrbit(mouse, viewport);
            UpdateMouseZoom(mouse, viewport);
        }

        // Update matrices before mouse raycasting.
        _camera.Update(viewport);

        UpdateMousePan(mouse, viewport);

        // Panning may have changed the camera target.
        _camera.Update(viewport);
    }

    private void UpdateKeyboard(
        KeyboardState keyboard,
        float elapsed)
    {
        float orbitAmount = CameraSpeed * elapsed;
        float panAmount = PanSpeed * elapsed;
        float zoomAmount = ZoomSpeed * elapsed;

        // Orbit
        if (keyboard.IsKeyDown(Keys.Left))
            _camera.Orbit(-orbitAmount, 0f);

        if (keyboard.IsKeyDown(Keys.Right))
            _camera.Orbit(orbitAmount, 0f);

        if (keyboard.IsKeyDown(Keys.Up))
            _camera.Orbit(0f, orbitAmount);

        if (keyboard.IsKeyDown(Keys.Down))
            _camera.Orbit(0f, -orbitAmount);

        // Pan
        Vector3 movement = Vector3.Zero;

        if (keyboard.IsKeyDown(Keys.A))
            movement.X -= panAmount;

        if (keyboard.IsKeyDown(Keys.D))
            movement.X += panAmount;

        if (keyboard.IsKeyDown(Keys.W))
            movement.Z -= panAmount;

        if (keyboard.IsKeyDown(Keys.S))
            movement.Z += panAmount;

        if (keyboard.IsKeyDown(Keys.Q))
            movement.Y -= panAmount;

        if (keyboard.IsKeyDown(Keys.E))
            movement.Y += panAmount;

        _camera.Pan(movement);

        // Zoom
        if (keyboard.IsKeyDown(Keys.OemPlus) ||
            keyboard.IsKeyDown(Keys.Add))
        {
            _camera.Zoom(-zoomAmount);
        }

        if (keyboard.IsKeyDown(Keys.OemMinus) ||
            keyboard.IsKeyDown(Keys.Subtract))
        {
            _camera.Zoom(zoomAmount);
        }
    }

    private void UpdateMouseOrbit(
        MouseInfo mouse,
        Viewport viewport)
    {
        if (!mouse.IsButtonDown(MouseButton.Middle) || !viewport.Bounds.Contains(mouse.Position))
        {
            return;
        }

        _camera.ApplyTrackballDrag(
            mouse.PreviousState.Position,
            mouse.Position,
            viewport);
    }

    private void UpdateMouseZoom(
        MouseInfo mouse,
        Viewport viewport)
    {
        if (!viewport.Bounds.Contains(mouse.Position))
            return;

        _camera.Zoom(
            -mouse.ScrollWheelDelta * MouseZoomSensitivity);
    }

    private void UpdateMousePan(
        MouseInfo mouse,
        Viewport viewport)
    {
        if (!viewport.Bounds.Contains(mouse.Position))
        {
            _rightButtonPressedInViewport = false;
            _rightDragMoved = false;
            return;
        }

        if (mouse.WasButtonJustPressed(MouseButton.Right))
        {
            _rightPressPosition = mouse.Position;

            _rightButtonPressedInViewport =
                viewport.Bounds.Contains(mouse.Position);

            _rightDragMoved = false;
        }

        if (mouse.IsButtonDown(MouseButton.Right) &&
            _rightButtonPressedInViewport)
        {
            float dx =
                mouse.Position.X - _rightPressPosition.X;

            float dy =
                mouse.Position.Y - _rightPressPosition.Y;

            bool startedDragging =
                !_rightDragMoved &&
                dx * dx + dy * dy >=
                RightDragThreshold * RightDragThreshold;

            if (startedDragging)
                _rightDragMoved = true;

            Point previousPosition = startedDragging
                ? _rightPressPosition
                : mouse.PreviousState.Position;

            if (_rightDragMoved)
            {
                TryPan(
                    previousPosition,
                    mouse.Position,
                    viewport);
            }
        }

        if (mouse.WasButtonJustReleased(MouseButton.Right))
        {
            _rightButtonPressedInViewport = false;
            _rightDragMoved = false;
        }
    }

    private bool TryPan(
        Point previousPosition,
        Point currentPosition,
        Viewport viewport)
    {
        // Horizontal plane passing through camera target.
        Plane plane = new Plane(
            Vector3.Up,
            -_camera.Target.Y);

        if (!_camera.TryGetPlanePoint(
            previousPosition,
            viewport,
            plane,
            out Vector3 previousPoint))
        {
            return false;
        }

        if (!_camera.TryGetPlanePoint(
            currentPosition,
            viewport,
            plane,
            out Vector3 currentPoint))
        {
            return false;
        }

        _camera.Pan(previousPoint - currentPoint);

        return true;
    }
}
