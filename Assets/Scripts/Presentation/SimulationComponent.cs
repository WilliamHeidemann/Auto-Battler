using System;
using System.Collections.Generic;
using System.Linq;
using Presentation.Containers;
using Presentation.Recipes;
using Simulation;
using Simulation.Abilities;
using Simulation.Core;
using Simulation.Models;
using Simulation.Models.Enums;
using Simulation.Strategies;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Presentation;

public class SimulationComponent : MonoBehaviour
{
    private BattleSimulation _battleSimulation;

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private WeaponRecipe[] _weaponRecipes;
    [SerializeField] private UnitPresentation _unitPresentation;

    private void Awake()
    {
        List<Unit> units = GoodUnits().Concat(EvilUnits()).ToList();
        Context context = new(units);
        _battleSimulation = new Simulation.BattleSimulation(context);
        
        foreach (Unit unit in units)
        {
            UnitPresentation unitPresentation = Instantiate(_unitPresentation, unit.Position, Quaternion.identity);
            unitPresentation.Unit = unit;
            unitPresentation.SetSprite(_characterSprites.Get(unit.Class), unit.Alignment);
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
            Weapon weapon = GetWeapon(c);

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

            IAbility ability = c switch
            {
                Class.Healer => new Heal(new Cast(2f)),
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
        _battleSimulation.Update(Time.deltaTime);
    }
}