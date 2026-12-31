using System;
using System.Collections.Generic;

namespace TheUnbornQueen.GamePlaySystems.Starships.Components;

public sealed class ComponentRegistry
{
    private readonly Dictionary<string, ComponentDefinition> _definitions
        = new(StringComparer.Ordinal);
    public int Count => _definitions.Count;
    public IEnumerable<ComponentDefinition> Definitions
        => _definitions.Values;
    public void Register(ComponentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (string.IsNullOrWhiteSpace(definition.ComponentID))
        {
            throw new ArgumentException(
                "Component definition must have a valid ID.",
                nameof(definition));
        }

        if (!_definitions.TryAdd(definition.ComponentID, definition))
        {
            throw new InvalidOperationException(
                $"A component definition with ID '{definition.ComponentID}' " +
                "is already registered.");
        }
    }

    public bool TryGet(
        string id,
        out ComponentDefinition? definition)
    {
        return _definitions.TryGetValue(id, out definition);
    }

    public ComponentDefinition Get(string id)
    {
        if (!_definitions.TryGetValue(id, out var definition))
        {
            throw new KeyNotFoundException(
                $"Component definition '{id}' was not found.");
        }

        return definition;
    }

    public bool Contains(string id)
    {
        return _definitions.ContainsKey(id);
    }

    public bool Remove(string id)
    {
        return _definitions.Remove(id);
    }

    public void Clear()
    {
        _definitions.Clear();
    }
}
