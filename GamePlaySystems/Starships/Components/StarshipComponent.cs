using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using TheUnbornQueen.CoreSystems.Input;

namespace TheUnbornQueen.GamePlaySystems.Starships.Components;

public class StarshipComponent: ISelectable
{
    public Guid Id { get; }
    public ComponentDefinition Definition { get; }
    public Vector3 LocalPosition { get; set; }
    public Quaternion Rotation { get; set; }
    public float Condition { get; private set; } = 1f;
    public bool IsEnabled { get; private set; } = true;
    public StarshipComponent(ComponentDefinition definition, Vector3 localPosition, Quaternion rotation)
    {
        ArgumentNullException.ThrowIfNull(definition);

        Id = Guid.NewGuid();

        Definition = definition;
        LocalPosition = localPosition;
        Rotation = rotation;
    }

    public void SetPosition(Vector3 position)
    {
        LocalPosition = position;
    }

    public void SetRotation(Quaternion rotation)
    {
        Rotation = rotation;
    }

    public void SetCondition(float condition)
    {
        Condition = MathHelper.Clamp(condition, 0f, 1f);
    }

    public void Enable()
    {
        IsEnabled = true;
    }

    public void Disable()
    {
        IsEnabled = false;
    }
    public SelectionData GetSelectionData()
    {
        return new SelectionData(
            Name: Definition.Name,
            Description: $"Component Type: {Definition.ComponentID}",
            OtherText: new List<string>
            {
            $"Mass: {Definition.Mass:N2} kg",
            $"Condition: {Condition:P0}",
            $"Enabled: {IsEnabled}",
            $"Position: {LocalPosition}",
            $"Rotation: {Rotation}"
            });
    }

    public void HandleInput()
    {
        // Component-specific input handling will go here.
    }
}
 