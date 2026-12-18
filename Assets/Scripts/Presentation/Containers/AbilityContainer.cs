using Presentation.Recipes.AbilityRecipes;
using UnityEngine;

namespace Presentation.Containers;

[CreateAssetMenu(fileName = "Ability Container", menuName = "Container/Ability Container", order = 0)]
public class AbilityContainer : ScriptableObject
{
    [SerializeField] private AbilityRecipe[] _abilityRecipes;
    public AbilityRecipe[] AbilityRecipes => _abilityRecipes;
}