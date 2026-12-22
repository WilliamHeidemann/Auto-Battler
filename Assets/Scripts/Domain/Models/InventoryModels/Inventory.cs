using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Domain.Models.InventoryModels.Consumables;

namespace Domain.Models.InventoryModels;

public class Inventory
{
    private readonly List<Equipment.Equipment> _equipment = [];
    private readonly List<Consumable> _consumables = [];
    private readonly List<Item> _slots;

    public int Capacity { get; }
    public ReadOnlyCollection<Equipment.Equipment> Equipment { get; }
    public ReadOnlyCollection<Consumable> Consumables { get; }
    public ReadOnlyCollection<Item> Slots { get; }
    public event Action Changed;

    public Inventory(int capacity)
    {
        Capacity = capacity;
        _slots = new List<Item>(new Item[capacity]);
        Equipment = _equipment.AsReadOnly();
        Consumables = _consumables.AsReadOnly();
        Slots = _slots.AsReadOnly();
    }

    public bool Add(Equipment.Equipment equipment) => Add(_equipment, equipment);
    public bool Add(Consumable consumable) => Add(_consumables, consumable);
    public bool Remove(Equipment.Equipment equipment) => Remove(_equipment, equipment);
    public bool Remove(Consumable consumable) => Remove(_consumables, consumable);

    public bool Move(int from, int to)
    {
        if (from == to || _slots[from] == null) return false;

        (_slots[from], _slots[to]) = (_slots[to], _slots[from]);
        Changed?.Invoke();
        return true;
    }

    public bool TransferTo(int from, Inventory destination, int to, Item expectedItem)
    {
        if (destination == null) throw new ArgumentNullException(nameof(destination));
        if (from < 0 || from >= Capacity || to < 0 || to >= destination.Capacity ||
            expectedItem == null || !ReferenceEquals(_slots[from], expectedItem))
            return false;

        if (ReferenceEquals(this, destination))
            return Move(from, to);

        Item displacedItem = destination._slots[to];
        RemoveFromCollection(expectedItem);
        destination.AddToCollection(expectedItem);
        if (displacedItem != null)
        {
            destination.RemoveFromCollection(displacedItem);
            AddToCollection(displacedItem);
        }

        _slots[from] = displacedItem;
        destination._slots[to] = expectedItem;
        Changed?.Invoke();
        destination.Changed?.Invoke();
        return true;
    }

    private void AddToCollection(Item item)
    {
        switch (item)
        {
            case Equipment.Equipment equipment:
                _equipment.Add(equipment);
                break;
            case Consumable consumable:
                _consumables.Add(consumable);
                break;
            default:
                throw new InvalidOperationException("Unsupported inventory item type.");
        }
    }

    private void RemoveFromCollection(Item item)
    {
        switch (item)
        {
            case Equipment.Equipment equipment:
                _equipment.Remove(equipment);
                break;
            case Consumable consumable:
                _consumables.Remove(consumable);
                break;
            default:
                throw new InvalidOperationException("Unsupported inventory item type.");
        }
    }

    private bool Add<T>(List<T> items, T item) where T : Item
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        int index = _slots.IndexOf(null);
        if (index < 0) return false;

        items.Add(item);
        _slots[index] = item;
        Changed?.Invoke();
        return true;
    }

    private bool Remove<T>(List<T> items, T item) where T : Item
    {
        if (!items.Remove(item)) return false;

        _slots[_slots.IndexOf(item)] = null;
        Changed?.Invoke();
        return true;
    }
}