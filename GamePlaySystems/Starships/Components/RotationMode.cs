namespace TheUnbornQueen.GamePlaySystems.Starships.Components;

public enum RotationMode
{
    /// <summary>
    /// Component cannot be rotated.
    /// </summary>
    Fixed,

    /// <summary>
    /// Component rotates in 90-degree increments.
    /// </summary>
    NinetyDegrees,

    /// <summary>
    /// Component supports arbitrary rotation angles.
    /// </summary>
    Free
}
