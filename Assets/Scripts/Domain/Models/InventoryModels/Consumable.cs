using Domain.Combat;

namespace Domain.Models.InventoryModels;

public abstract class Consumable : Item
{
    public abstract void Consume(Unit consumer, Context context);
}