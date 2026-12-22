using Domain.Models;
using Domain.Models.InventoryModels;
using Domain.Models.InventoryModels.Consumables;
using UnityEngine;

namespace Presentation.Recipes;

[CreateAssetMenu(fileName = "New Health Potion", menuName = "Health Potion Recipe", order = 0)]
public class HealthPotionRecipe : ConsumableRecipe
{
    [SerializeField] private int _amountToHeal;

    public override Consumable Create() => new HealthPotion
    {
        Name = name,
        Rarity = _rarity,
        Sprite = Sprite,
        AmountToHeal = _amountToHeal
    };
}
