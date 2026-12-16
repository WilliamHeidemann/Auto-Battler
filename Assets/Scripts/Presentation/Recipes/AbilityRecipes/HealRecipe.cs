using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

[CreateAssetMenu(fileName = "Heal Recipe", menuName = "Heal Recipe", order = 0)]
public class HealRecipe : ScriptableObject
{
    public Sprite Sprite;
    public int HealAmount;
    public float CastTime;
    public Heal Create() => new Heal(new Cast(CastTime), HealAmount);
}