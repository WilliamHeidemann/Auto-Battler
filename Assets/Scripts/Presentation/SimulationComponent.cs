using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using Domain.Abilities;
using Domain.Core;
using Domain.Models;
using Domain.Models.Enums;
using Domain.TargetStrategies;
using Presentation.Containers;
using Presentation.Recipes;
using Presentation.Recipes.AbilityRecipes;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Presentation;

public class SimulationComponent : MonoBehaviour
{
    private Simulation _simulation;

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private WeaponRecipe[] _weaponRecipes;
    [SerializeField] private HealRecipe _healRecipe;
    [SerializeField] private UnitPresentation _unitPresentation;

    private void Awake()
    {
        List<Unit> units = GoodUnits().Concat(EvilUnits()).ToList();
        Context context = new(units);
        _simulation = new Simulation(context);

        foreach (Unit unit in units)
        {
            UnitPresentation unitPresentation = Instantiate(_unitPresentation, unit.Position, Quaternion.identity);
            unitPresentation.Unit = unit;
            unitPresentation.SetSprite(_characterSprites.Get(unit.Class), unit.Alignment);
            unitPresentation.WeaponIcon = _weaponRecipes.First(w => w.WeaponType == ClassWeapons.Get(unit.Class)).Icon;
        }
    }

    private List<Unit> GoodUnits()
    {
        Class[] characters =
        [
            Class.Healer,
            Class.Warrior,
            Class.Warrior,
            Class.Hunter,
            Class.Rogue
        ];

        return Units(characters, Alignment.Good);
    }

    private List<Unit> EvilUnits()
    {
        Class[] characters =
        [
            Class.Healer,
            Class.Rogue,
            Class.Warrior,
            Class.Hunter,
            Class.Hunter
        ];

        return Units(characters, Alignment.Evil);
    }

    private List<Unit> Units(IEnumerable<Class> characterTypes, Alignment alignment)
    {
        return characterTypes.Select(c =>
        {
            float startingX = alignment switch
            {
                Alignment.Good => Random.Range(-10f, -4f),
                Alignment.Evil => Random.Range(4f, 10f),
                _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, null)
            };

            ITargetStrategy targetStrategy = c switch
            {
                Class.Healer => new FindLowestHealthAlly(),
                _ => new FindNearestEnemy()
            };

            Weapon weapon = GetWeapon(c);

            IAbility ability = c switch
            {
                Class.Healer => _healRecipe.Create(),
                _ => new WeaponHit(weapon)
            };

            Unit unit = new(
                alignment: alignment,
                position: new Vector2(startingX, Random.Range(-4f, 3f)),
                @class: c,
                ability, targetStrategy);

            return unit;
        }).ToList();
    }

    private Weapon GetWeapon(Class @class)
    {
        return _weaponRecipes
            .Where(w => w.WeaponType == ClassWeapons.Get(@class))
            .ToList()
            .RandomElement()
            .Create();
    }

    private void Update()
    {
        if (_simulation.IsOver)
        {
            Debug.Log("Simulation Over");
        }
        else
        {
            _simulation.Update(Time.deltaTime * 5f);
        }
    }
}