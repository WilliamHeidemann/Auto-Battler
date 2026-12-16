using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Domain.Combat;
using Domain.Models.Enums;
using UnityEngine;

namespace Domain.Models;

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
        if (capacity < 0) throw new ArgumentOutOfRangeException(nameof(capacity));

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
        if (from < 0 || from >= Capacity) throw new ArgumentOutOfRangeException(nameof(from));
        if (to < 0 || to >= Capacity) throw new ArgumentOutOfRangeException(nameof(to));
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

public abstract class Item
{
    public required string Name { get; init; }
    public required Rarity Rarity { get; init; }
    public Sprite Sprite { get; init; }
}

public class Equipment : Item
{
    public Stats Stats { get; init; } = new();
}

public class Stats
{
    public int Stamina { get; init; }
    public int Strength { get; init; }
    public int Intellect { get; init; }
}

public abstract class Consumable : Item
{
    public abstract void Consume(Unit consumer, Context context);
}

public class HealthPotion : Consumable
{
    public required int AmountToHeal { get; init; }
    
    public override void Consume(Unit consumer, Context context)
    {
        consumer.ChangeHealth(AmountToHeal);
    }
}