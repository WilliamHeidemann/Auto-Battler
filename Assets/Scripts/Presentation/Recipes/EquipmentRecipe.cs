using Domain.Models;
using Domain.Models.InventoryModels;
using Domain.Models.InventoryModels.Equipment;
using UnityEngine;

namespace Presentation.Recipes;

[CreateAssetMenu(fileName = "New Equipment", menuName = "Equipment Recipe", order = 0)]
public class EquipmentRecipe : ItemRecipe
{
    [SerializeField] private int _stamina;
    [SerializeField] private int _attackPower;
    [SerializeField] private int _spellPower;

    public Equipment Create() => new()
    {
        Name = name,
        Rarity = _rarity,
        Sprite = Sprite,
        Stats = new Stats
        {
            Stamina = _stamina,
            AttackPower = _attackPower,
            SpellPower = _spellPower
        }
    };
}
