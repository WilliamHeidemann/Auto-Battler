using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

[CreateAssetMenu(fileName = "New Bolt Recipe", menuName = "Bolt Recipe", order = 0)]
public class BoltRecipe : ScriptableObject
{
    public Sprite Sprite;
    public int Damage;
    public float CastTime;
    public Firebolt Create() => new(new Cast(CastTime), Damage);
}