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

    public int Capacity { get; }
    public ReadOnlyCollection<Equipment> Equipment { get; }
    public ReadOnlyCollection<Consumable> Consumables { get; }
    public event Action Changed;

    public Inventory(int capacity)
    {
        Capacity = capacity;
        Equipment = _equipment.AsReadOnly();
        Consumables = _consumables.AsReadOnly();
    }

    public bool Add(Equipment equipment) => Add(_equipment, equipment);
    public bool Add(Consumable consumable) => Add(_consumables, consumable);
    public bool Remove(Equipment equipment) => Remove(_equipment, equipment);
    public bool Remove(Consumable consumable) => Remove(_consumables, consumable);

    private bool Add<T>(List<T> items, T item)
    {
        if (_equipment.Count + _consumables.Count >= Capacity)
        {
            return false;
        }
        
        items.Add(item);
        Changed?.Invoke();
        return true;
    }

    private bool Remove<T>(List<T> items, T item)
    {
        if (!items.Remove(item)) return false;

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