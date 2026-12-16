using System.Collections.Generic;
using Domain.Models.InventoryModels;

namespace Domain.Models;

public class Roster
{
    public List<Member> Units { get; } = [];
}

public class Member(Unit unit, Inventory inventory)
{
    public Unit Unit = unit;
    public Inventory Inventory = inventory;
    public string Name { get; init; }
    public Stats Stats { get; init; }
}