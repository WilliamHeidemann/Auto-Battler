using Domain.Combat;

namespace Domain.Models.InventoryModels.Consumables;

public class HealthPotion : Consumable
{
    public required int AmountToHeal { get; init; }
    
    public override void Consume(Unit consumer, Simulation simulation)
    {
        consumer.ChangeHealth(AmountToHeal);
    }
}