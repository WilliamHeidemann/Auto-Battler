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

[Serializable]
public class Encounter
{
    [SerializeField] private CreatureType[] _creatures;

    public CreatureType[] Creatures => _creatures;
}

public class SimulationComponent : MonoBehaviour
{
    private WaveSimulation _simulation;
    private readonly Dictionary<Unit, UnitPresentation> _presentations = new();

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private CreatureSprites _creatureSprites;
    [SerializeField] private WeaponRecipe[] _weaponRecipes;
    [SerializeField] private WeaponRecipe _creatureWeapon;
    [SerializeField] private HealRecipe _healRecipe;
    [SerializeField] private UnitPresentation _unitPresentation;
    [SerializeField] private Encounter[] _encounters;

    private void Awake()
    {
        List<Unit> goodUnits = GoodUnits();
        _simulation = new WaveSimulation(goodUnits, _encounters.Select(encounter => encounter.Creatures).ToArray(), CreateCreature);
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

        return characters.Select(c =>
        {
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
                alignment: Alignment.Good,
                position: new Vector2(Random.Range(-10f, -4f), Random.Range(-4f, 3f)),
                ability, targetStrategy);

            Present(unit, _characterSprites.Get(c), _weaponRecipes.First(w => w.WeaponType == ClassWeapons.Get(c)).Icon);
            return unit;
        }).ToList();
    }

    private Unit CreateCreature(CreatureType creatureType)
    {
        Unit unit = CreatureUnit.Create(
            new Vector2(Random.Range(4f, 10f), Random.Range(-4f, 3f)),
            _creatureWeapon.Create());
        Present(unit, _creatureSprites.Get(creatureType), _creatureWeapon.Icon);
        return unit;
    }

    private void Present(Unit unit, Sprite sprite, Sprite icon)
    {
        UnitPresentation presentation = Instantiate(_unitPresentation, unit.Position, Quaternion.identity);
        presentation.Unit = unit;
        presentation.SetSprite(sprite, unit.Alignment);
        presentation.WeaponIcon = icon;
        _presentations.Add(unit, presentation);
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
        if (_simulation.Outcome != WaveOutcome.InProgress) return;

        _simulation.Update(Time.deltaTime);
        foreach (Unit dead in _presentations.Keys.Where(unit => unit.Health.IsDead).ToList())
        {
            Destroy(_presentations[dead].gameObject);
            _presentations.Remove(dead);
        }

        if (_simulation.Outcome != WaveOutcome.InProgress)
        {
            Debug.Log(_simulation.Outcome == WaveOutcome.Victory ? "All waves defeated!" : "All good units defeated.");
        }
    }
}
