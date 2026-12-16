using System.Collections.Generic;
using Domain.Combat;
using Domain.Models.Enums;

namespace Domain.Models;

public class Inventory(int capacity)
{
    public int Capacity { get; } = capacity;
    private List<Item> Items { get; } = [];

    public bool Add(Item item)
    {
        if (Items.Count >= Capacity)
        {
            return false;
        }
        
        Items.Add(item);
        return true;
    }

    public bool Remove(Item item)
    {
        return Items.Remove(item);
    }
}

public abstract class Item
{
    public required string Name { get; init; }
    public required Rarity Rarity { get; init; }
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