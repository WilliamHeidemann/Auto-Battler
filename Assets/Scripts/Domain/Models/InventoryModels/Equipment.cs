namespace Domain.Models.InventoryModels;

public class Equipment : Item
{
    public Stats Stats { get; init; } = new();
}