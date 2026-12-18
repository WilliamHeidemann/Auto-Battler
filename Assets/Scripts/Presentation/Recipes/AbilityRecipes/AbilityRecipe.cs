using System;
using Domain.Combat.Abilities;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

public abstract class AbilityRecipe : ScriptableObject
{
    public Sprite Sprite;
    public abstract IAbility Create();
}