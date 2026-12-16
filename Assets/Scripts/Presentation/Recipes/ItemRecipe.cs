using UnityEngine;

namespace Presentation.Recipes;

[CreateAssetMenu(fileName = "New Item", menuName = "Item Recipe", order = 0)]
public class ItemRecipe : ScriptableObject
{
    [SerializeField] private Sprite _sprite;
    public Sprite Sprite => _sprite;
}