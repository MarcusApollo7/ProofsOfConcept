using System;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public sealed class ComponentPlacementPreview
{
    public ComponentDefinition Definition { get; }

    public ComponentPlacement3D Placement { get; private set; }

    public PlacementResult Validation { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsValid => IsActive && HasPosition && Validation.IsValid;

    public bool HasPosition { get; private set; }

    public ComponentPlacementPreview(
        ComponentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        Definition = definition;

        Placement = new ComponentPlacement3D(
            GridPosition3D.Zero);

        Validation = PlacementResult.Failed(
            PlacementFailure.NotConnected,
            "Placement has not been validated.");

        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdatePosition(
        GridPosition3D gridPosition,
        ShipBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        Placement = Placement.MoveTo(gridPosition);

        HasPosition = true;

        Validate(builder);
    }

    public void Hide()
    {
        HasPosition = false;
    }

    public void Rotate(
        RotationAxis axis,
        int quarterTurns,
        ShipBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        Placement = Placement.Rotate(axis, quarterTurns);

        Validate(builder);
    }

    public void Validate(ShipBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        Validation = builder.ValidatePlacement(
            Definition,
            Placement);
    }
}