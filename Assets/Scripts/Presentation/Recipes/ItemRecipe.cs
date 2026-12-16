using Domain.Models;
using Domain.Models.Enums;
using UnityEngine;

namespace Presentation.Recipes;

public class ItemRecipe : ScriptableObject
{
    public Sprite Sprite => _sprite;
    [SerializeField] private Sprite _sprite;
    [SerializeField] protected Rarity _rarity;
}

[CreateAssetMenu(fileName = "New Equipment", menuName = "Equipment Recipe", order = 0)]
public class EquipmentRecipe : ItemRecipe
{
    [SerializeField] private int _stamina;
    [SerializeField] private int _strength;
    [SerializeField] private int _intellect;

    public Equipment Create => new()
    {
        Name = name,
        Rarity = _rarity,
        Stats = new Stats
        {
            Stamina = _stamina,
            Strength = _strength,
            Intellect = _intellect
        }
    };
}

[CreateAssetMenu(fileName = "New Health Potion", menuName = "Health Potion Recipe", order = 0)]
public class HealthPotionRecipe : ItemRecipe
{
    [SerializeField] private int _amountToHeal;

    public HealthPotion Create => new()
    {
        Name = name,
        Rarity = _rarity,
        AmountToHeal = _amountToHeal
    };
}