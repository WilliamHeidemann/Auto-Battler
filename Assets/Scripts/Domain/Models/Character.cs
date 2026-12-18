using Domain.Models.InventoryModels;

namespace Domain.Models;

public class Character(Unit unit)
{
    public readonly Unit Unit = unit;
    public string Name { get; init; }
}