using Domain.Models.Enums;
using UnityEngine;

namespace Presentation.Recipes;

public abstract class ItemRecipe : ScriptableObject
{
    public Sprite Sprite => _sprite;
    [SerializeField] private Sprite _sprite;
    [SerializeField] protected Rarity _rarity;
}