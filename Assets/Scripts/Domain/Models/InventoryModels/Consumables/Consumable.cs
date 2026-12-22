using Domain.Combat;

namespace Domain.Models.InventoryModels.Consumables;

public abstract class Consumable : Item
{
    public abstract void Consume(Unit consumer, Simulation simulation);
}