using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Domain.Models.InventoryModels;

public class Inventory
{
    private readonly List<Equipment> _equipment = [];
    private readonly List<Consumable> _consumables = [];
    private readonly List<Item> _slots;

    public int Capacity { get; }
    public ReadOnlyCollection<Equipment> Equipment { get; }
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

    public bool Add(Equipment equipment) => Add(_equipment, equipment);
    public bool Add(Consumable consumable) => Add(_consumables, consumable);
    public bool Remove(Equipment equipment) => Remove(_equipment, equipment);
    public bool Remove(Consumable consumable) => Remove(_consumables, consumable);

    public bool Move(int from, int to)
    {
        if (from == to || _slots[from] == null) return false;

        (_slots[from], _slots[to]) = (_slots[to], _slots[from]);
        Changed?.Invoke();
        return true;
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