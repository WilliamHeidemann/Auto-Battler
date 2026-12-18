using Domain.Models;
using Domain.Models.InventoryModels;
using UnityEngine;

namespace Presentation.Recipes;

[CreateAssetMenu(fileName = "New Equipment", menuName = "Equipment Recipe", order = 0)]
public class EquipmentRecipe : ItemRecipe
{
    [SerializeField] private int _stamina;
    [SerializeField] private int _strength;
    [SerializeField] private int _intellect;

    public Equipment Create() => new()
    {
        Name = name,
        Rarity = _rarity,
        Sprite = Sprite,
        Stats = new Stats
        {
            Stamina = _stamina,
            AttackPower = _strength,
            SpellPower = _intellect
        }
    };
}
