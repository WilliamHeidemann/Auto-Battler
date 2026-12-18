using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

[CreateAssetMenu(fileName = "New Bolt Recipe", menuName = "Ability/Bolt Recipe", order = 0)]
public class BoltRecipe : AbilityRecipe
{
    public int Damage;
    public float CastTime;
    public override IAbility Create() => new Firebolt(new Cast(CastTime), Damage, Priority);
}