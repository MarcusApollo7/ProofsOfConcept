using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace TheUnbornQueen.CoreSystems.Graphics.Camera;


public sealed class OrbitCamera3D
{
    // Camera state
    public float Yaw { get; set; } = 0.6f;
    public float Pitch { get; set; } = 0.4f;
    public float Distance { get; set; } = 14f;

    public Vector3 Target { get; set; } = Vector3.Zero;

    // Camera configuration
    public float MinDistance { get; set; } = 5f;
    public float MaxDistance { get; set; } = 40f;

    public float MinPitch { get; set; } = -1.4f;
    public float MaxPitch { get; set; } = 1.4f;

    public float FieldOfView { get; set; } =
        MathHelper.ToRadians(45f);

    public float NearPlane { get; set; } = 0.1f;
    public float FarPlane { get; set; } = 100f;

    // Calculated camera properties
    public Vector3 Position { get; private set; }

    public Matrix View { get; private set; } = Matrix.Identity;
    public Matrix Projection { get; private set; } = Matrix.Identity;

    public void Update(Viewport viewport)
    {
        Pitch = MathHelper.Clamp(Pitch, MinPitch, MaxPitch);
        Distance = MathHelper.Clamp(
            Distance,
            MinDistance,
            MaxDistance);

        float horizontalDistance =
            Distance * MathF.Cos(Pitch);

        Position = Target + new Vector3(
            horizontalDistance * MathF.Sin(Yaw),
            Distance * MathF.Sin(Pitch),
            horizontalDistance * MathF.Cos(Yaw));

        View = Matrix.CreateLookAt(
            Position,
            Target,
            Vector3.Up);

        Projection = Matrix.CreatePerspectiveFieldOfView(
            FieldOfView,
            viewport.AspectRatio,
            NearPlane,
            FarPlane);
    }

    // --------------------------------------------
    // Camera movement
    // --------------------------------------------

    public void Orbit(float yawDelta, float pitchDelta)
    {
        Yaw += yawDelta;
        Pitch += pitchDelta;
    }

    public void Pan(Vector3 movement)
    {
        Target += movement;
    }

    public void Zoom(float amount)
    {
        Distance = MathHelper.Clamp(
            Distance + amount,
            MinDistance,
            MaxDistance);
    }

    // --------------------------------------------
    // Trackball rotation
    // --------------------------------------------

    public void ApplyTrackballDrag(
        Point previousPosition,
        Point currentPosition,
        Viewport viewport)
    {
        Vector3 start = MapToTrackball(
            previousPosition,
            viewport);

        Vector3 end = MapToTrackball(
            currentPosition,
            viewport);

        Vector3 cameraOffset = new(
            Distance * MathF.Cos(Pitch) * MathF.Sin(Yaw),
            Distance * MathF.Sin(Pitch),
            Distance * MathF.Cos(Pitch) * MathF.Cos(Yaw));

        Vector3 cameraDirection =
            Vector3.Normalize(cameraOffset);

        Vector3 cameraForward = -cameraDirection;

        Vector3 cameraRight = Vector3.Normalize(
            Vector3.Cross(cameraForward, Vector3.Up));

        Vector3 cameraUp =
            Vector3.Cross(cameraRight, cameraForward);

        start =
            cameraRight * start.X +
            cameraUp * start.Y +
            cameraDirection * start.Z;

        end =
            cameraRight * end.X +
            cameraUp * end.Y +
            cameraDirection * end.Z;

        Vector3 rotationAxis =
            Vector3.Cross(end, start);

        float axisLengthSquared =
            rotationAxis.LengthSquared();

        if (axisLengthSquared < 0.000001f)
            return;

        float angle = MathF.Acos(
            MathHelper.Clamp(
                Vector3.Dot(start, end),
                -1f,
                1f));

        Quaternion rotation =
            Quaternion.CreateFromAxisAngle(
                Vector3.Normalize(rotationAxis),
                angle);

        cameraOffset = Vector3.Transform(
            cameraOffset,
            rotation);

        Yaw = MathF.Atan2(
            cameraOffset.X,
            cameraOffset.Z);

        Pitch = MathF.Asin(
            MathHelper.Clamp(
                cameraOffset.Y / Distance,
                -1f,
                1f));
    }

    private static Vector3 MapToTrackball(
        Point position,
        Viewport viewport)
    {
        float radius = Math.Max(
            1f,
            Math.Min(viewport.Width, viewport.Height) * 0.5f);

        float x =
            (position.X - (viewport.X + viewport.Width * 0.5f))
            / radius;

        float y =
            ((viewport.Y + viewport.Height * 0.5f) - position.Y)
            / radius;

        float distanceSquared = x * x + y * y;

        if (distanceSquared <= 1f)
        {
            return new Vector3(
                x,
                y,
                MathF.Sqrt(1f - distanceSquared));
        }

        float inverseDistance =
            1f / MathF.Sqrt(distanceSquared);

        return new Vector3(
            x * inverseDistance,
            y * inverseDistance,
            0f);
    }

    // --------------------------------------------
    // Screen-to-world calculations
    // --------------------------------------------

    public Ray GetMouseRay(
        Point screenPosition,
        Viewport viewport)
    {
        Vector3 nearPoint = viewport.Unproject(
            new Vector3(
                screenPosition.X,
                screenPosition.Y,
                0f),
            Projection,
            View,
            Matrix.Identity);

        Vector3 farPoint = viewport.Unproject(
            new Vector3(
                screenPosition.X,
                screenPosition.Y,
                1f),
            Projection,
            View,
            Matrix.Identity);

        return new Ray(
            nearPoint,
            Vector3.Normalize(farPoint - nearPoint));
    }

    public bool TryGetPlanePoint(
        Point screenPosition,
        Viewport viewport,
        Plane plane,
        out Vector3 point)
    {
        Ray ray = GetMouseRay(
            screenPosition,
            viewport);

        float? distance = ray.Intersects(plane);

        if (!distance.HasValue)
        {
            point = Vector3.Zero;
            return false;
        }

        point = ray.Position + ray.Direction * distance.Value;

        return true;
    }

    // --------------------------------------------
    // Screen-space projection
    // --------------------------------------------

    public Vector3 WorldToScreen(
        Vector3 worldPosition,
        Viewport viewport)
    {
        return viewport.Project(
            worldPosition,
            Projection,
            View,
            Matrix.Identity);
    }
}