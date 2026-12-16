using Domain.Combat;

namespace Domain.Models.InventoryModels;

public class HealthPotion : Consumable
{
    public required int AmountToHeal { get; init; }
    
    public override void Consume(Unit consumer, Context context)
    {
        consumer.ChangeHealth(AmountToHeal);
    }
}