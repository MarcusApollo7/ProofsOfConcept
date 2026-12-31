using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace TheUnbornQueen.GamePlaySystems.Character.Items;

public interface IInventoryContainer
{
    int? MaxVolume { get; set; }
    string Name { get; set; }
    string Description { get; set; }
    IReadOnlyList<IInventoryItem> Items { get; }
    float TotalWeight { get; }
    bool TryAddItem(IInventoryItem item);
    bool RemoveItem(IInventoryItem item);
}

public class InventoryBase : IInventoryContainer
{
    private readonly List<IInventoryItem> _items = [];
    private readonly ReadOnlyCollection<IInventoryItem> _itemsView;
    private int? _maxVolume;

    public string Name { get; set; }
    public string Description { get; set; }
    public int? MaxVolume
    {
        get => _maxVolume;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Inventory capacity cannot be negative.");
            if (value.HasValue && value.Value < _items.Count)
                throw new InvalidOperationException("Inventory capacity cannot be lower than its current item count.");

            _maxVolume = value;
        }
    }

    public IReadOnlyList<IInventoryItem> Items => _itemsView;
    public float TotalWeight => _items.Sum(item => item.Weight);
    public bool IsShowing { get; set; }

    public InventoryBase()
    {
        _itemsView = _items.AsReadOnly();
    }

    public bool CanAddItem(IInventoryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!float.IsFinite(item.Weight) || item.Weight < 0f)
            throw new ArgumentOutOfRangeException(nameof(item), "Item weight must be finite and non-negative.");

        return !_items.Any(existing => ReferenceEquals(existing, item)) &&
            (!_maxVolume.HasValue || _items.Count < _maxVolume.Value);
    }

    public bool TryAddItem(IInventoryItem item)
    {
        if (!CanAddItem(item))
            return false;

        _items.Add(item);
        return true;
    }

    public bool ContainsItem(IInventoryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return _items.Any(existing => ReferenceEquals(existing, item));
    }

    public bool RemoveItem(IInventoryItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        int index = _items.FindIndex(existing => ReferenceEquals(existing, item));
        if (index < 0)
            return false;

        _items.RemoveAt(index);
        return true;
    }
}

public class PlayerInventory : InventoryBase
{
}
