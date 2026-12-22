using System;
using Domain.Models;
using Domain.Models.Enums;
using UnityEngine;

namespace Presentation.Recipes;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon", order = 0)]
public class WeaponRecipe : ScriptableObject
{
    [SerializeField] private Sprite _icon;
    [SerializeField] private float _damage;
    [SerializeField] private float _range;
    [SerializeField] private float _timeBetweenAttacks;
    [SerializeField] private WeaponType _weaponType;
    [SerializeField] private Rarity _rarity;
    
    public Weapon Create() => new(_timeBetweenAttacks, _damage, _range, _weaponType)
    {
        Name = name,
        Rarity = _rarity,
        Sprite = _icon
    };

    public Sprite Icon => _icon;

    public WeaponType WeaponType => _weaponType;
}