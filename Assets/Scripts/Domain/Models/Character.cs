using Domain.Models.InventoryModels;

namespace Domain.Models;

public class Character(Unit unit, Inventory inventory)
{
    public readonly Unit Unit = unit;
    public readonly Inventory Inventory = inventory;
    public string Name { get; init; }
}