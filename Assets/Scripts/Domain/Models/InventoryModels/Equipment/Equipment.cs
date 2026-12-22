namespace Domain.Models.InventoryModels.Equipment;

public class Equipment : Item
{
    public Stats Stats { get; init; } = new();
}