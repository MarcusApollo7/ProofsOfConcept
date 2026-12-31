#nullable enable

using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TheUnbornQueen.GamePlaySystems.Starships.Components;

namespace TheUnbornQueen.GamePlaySystems.Starships.Simulation;

public class StarshipObject
{
    public List<StarshipComponent> Components { get; } = new();
    
    public Guid Id { get; } = Guid.NewGuid();

    public string Name { get; set; }

    public int ComponentCount => Components.Count;

    public float TotalMass =>
        Components.Sum(c => c.Definition.Mass);

    public Vector3 CenterOfMass
    {
        get
        {
            float totalMass = TotalMass;

            if (totalMass <= 0f)
                return Vector3.Zero;

            Vector3 weightedPosition = Vector3.Zero;

            foreach (var component in Components)
            {
                weightedPosition +=
                    component.LocalPosition *
                    component.Definition.Mass;
            }

            return weightedPosition / totalMass;
        }
    }

    public StarshipObject(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Starship name cannot be empty.",
                nameof(name));
        }
        Name = name;
    }
    public void AddComponent(StarshipComponent component)
    {
        ArgumentNullException.ThrowIfNull(component);

        if (Components.Any(c => c.Id == component.Id))
        {
            throw new InvalidOperationException(
                $"Component '{component.Id}' is already installed.");
        }

        Components.Add(component);
    }
    public bool RemoveComponent(Guid componentId)
    {
        int index = Components.FindIndex(
            c => c.Id == componentId);

        if (index < 0)
            return false;

        Components.RemoveAt(index);
        return true;
    }

    public StarshipComponent? GetComponent(Guid componentId)
    {
        return Components.FirstOrDefault(
            c => c.Id == componentId);
    }
}
