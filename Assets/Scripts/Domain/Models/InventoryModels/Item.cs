using Domain.Models.Enums;
using UnityEngine;

namespace Domain.Models.InventoryModels;

public abstract class Item
{
    public required string Name { get; init; }
    public required Rarity Rarity { get; init; }
    public required Sprite Sprite { get; init; }
}