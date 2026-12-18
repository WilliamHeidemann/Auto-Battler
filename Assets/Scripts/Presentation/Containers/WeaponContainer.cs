using System.Collections.Generic;
using System.Linq;
using Domain.Models.Enums;
using Presentation.Recipes;
using UnityEngine;

namespace Presentation.Containers;

[CreateAssetMenu(fileName = "Weapon Container", menuName = "Container/Weapon Container", order = 0)]
public class WeaponContainer : ScriptableObject
{
    [SerializeField] private List<WeaponRecipe> _weaponRecipes;
    public List<WeaponRecipe> WeaponRecipes => _weaponRecipes;

    public IEnumerable<WeaponRecipe> Get(WeaponType weaponType) => _weaponRecipes.Where(w => w.WeaponType == weaponType);
}