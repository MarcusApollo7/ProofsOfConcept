using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using TheUnbornQueen.GamePlaySystems.Starships.Components;
using TheUnbornQueen.GamePlaySystems.Starships.Simulation;

namespace TheUnbornQueen.GamePlaySystems.Starships.Construction;

public class ShipBuilder
{
    private readonly StarshipObject _ship;
    private readonly ComponentRegistry _registry;
    private readonly ConstructionGrid3D _grid;
    private readonly PlacementValidator _validator;

    private readonly Dictionary<Guid, (ComponentDefinition Definition, ComponentPlacement3D Placement)> _placements = new();

    public StarshipObject Ship => _ship;

    public ShipBuilder(StarshipObject ship, ComponentRegistry registry, ConstructionGrid3D grid, PlacementValidator validator)
    {
        ArgumentNullException.ThrowIfNull(ship);
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(grid);
        ArgumentNullException.ThrowIfNull(validator);

        _ship = ship;
        _registry = registry;
        _grid = grid;
        _validator = validator;
    }

    // Adds a new component to the ship.
    public StarshipComponent AddComponent(string definitionId, ComponentPlacement3D placement)
    {
        ComponentDefinition definition =
            _registry.Get(definitionId);

        PlacementResult result = _validator.Validate(
            definition,
            placement,
            _placements);

        if (!result.IsValid)
        {
            throw new InvalidOperationException(result.Message);
        }

        Vector3 localPosition =
            placement.GetLocalCenter(definition, _grid);

        var component = new StarshipComponent(
            definition,
            localPosition,
            placement.Rotation);

        _ship.AddComponent(component);

        _placements.Add(
            component.Id,
            (definition, placement));

        return component;
    }

    // Removes an existing component.
    public bool RemoveComponent(Guid componentId)
    {
        if (!_placements.ContainsKey(componentId))
            return false;

        if (!_ship.RemoveComponent(componentId))
            return false;

        _placements.Remove(componentId);

        return true;
    }

    // Moves an existing component.
    public PlacementResult MoveComponent(Guid componentId, ComponentPlacement3D newPlacement)
    {
        if (!_placements.TryGetValue(componentId, out var entry))
        {
            return PlacementResult.Failed(
                PlacementFailure.NotConnected,
                "Component was not found.");
        }

        PlacementResult result = _validator.Validate(
            entry.Definition,
            newPlacement,
            _placements,
            componentId);

        if (!result.IsValid)
            return result;

        StarshipComponent? component =
            _ship.GetComponent(componentId);

        if (component is null)
        {
            throw new InvalidOperationException(
                "Builder and spaceship are out of sync.");
        }

        Vector3 localPosition =
            newPlacement.GetLocalCenter(entry.Definition, _grid);

        component.SetPosition(localPosition);
        component.SetRotation(newPlacement.Rotation);

        _placements[componentId] =
            (entry.Definition, newPlacement);

        return PlacementResult.Success();
    }

    public PlacementResult RotateComponent(
    Guid componentId,
    RotationAxis axis,
    int quarterTurns = 1)
    {
        if (!_placements.TryGetValue(componentId, out var entry))
        {
            return PlacementResult.Failed(
                PlacementFailure.NotConnected,
                "Component was not found.");
        }

        ComponentPlacement3D newPlacement =
            entry.Placement.Rotate(axis, quarterTurns);

        return MoveComponent(componentId, newPlacement);
    }

    public bool TryGetPlacement(Guid componentId, out ComponentPlacement3D placement)
    {
        if (_placements.TryGetValue(componentId, out var entry))
        {
            placement = entry.Placement;
            return true;
        }

        placement = default;
        return false;
    }

    public PlacementResult ValidatePlacement(ComponentDefinition definition, ComponentPlacement3D placement)
    {
        ArgumentNullException.ThrowIfNull(definition);

        return _validator.Validate(
            definition,
            placement,
            _placements);
    }
}
