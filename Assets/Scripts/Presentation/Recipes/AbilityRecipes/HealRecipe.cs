using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

[CreateAssetMenu(fileName = "Heal Recipe", menuName = "Ability/Heal Recipe", order = 0)]
public class HealRecipe : AbilityRecipe
{
    public int HealAmount;
    public float CastTime;
    public override IAbility Create() => new Heal(new Cast(CastTime), HealAmount, Priority);
}