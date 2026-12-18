using System;
using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using UnityEngine;

namespace Presentation.Recipes.AbilityRecipes;

public abstract class AbilityRecipe : ScriptableObject
{
    public Sprite Sprite;
    public Priority Priority;
    public abstract IAbility Create();
}