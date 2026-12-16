using System.Collections.Generic;

namespace Domain.Models;

public class Inventory(int capacity)
{
    public int Capacity { get; } = capacity;
    private List<Item> Items { get; } = [];

    public bool Add(Item item)
    {
        if (Items.Count < Capacity)
        {
            return false;
        }
        
        Items.Add(item);
        return true;
    }
}

public abstract class Item;
public class Ring : Item;