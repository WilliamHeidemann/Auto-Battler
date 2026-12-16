using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using Domain.Combat;
using Domain.Combat.Abilities;
using Domain.Combat.TargetStrategies;
using Domain.Core;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using Presentation.Containers;
using Presentation.Recipes;
using Presentation.Recipes.AbilityRecipes;
using Presentation.UIToolkit;
using UnityEngine;
using UnityEngine.UIElements;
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
    private readonly Inventory _inventory = new(15);
    private readonly Roster _roster = new();
    private InventoryPresenter _inventoryPresenter;
    private CharacterSheetPresenter _characterSheetPresenter;
    private readonly List<CharacterSheetEntry> _characterSheetEntries = new();

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private CreatureSprites _creatureSprites;
    [SerializeField] private WeaponContainer _weaponContainer;
    [SerializeField] private WeaponRecipe _creatureWeapon;
    [SerializeField] private HealRecipe _healRecipe;
    [SerializeField] private UnitPresentation _unitPresentation;
    [SerializeField] private Encounter[] _encounters;

    [SerializeField] private PanelRenderer _inventoryPanel;
    [SerializeField] private ConsumableRecipe[] _startingConsumables;
    [SerializeField] private EquipmentRecipe[] _startingEquipment;

    private void Awake()
    {
        List<Unit> goodUnits = GoodUnits();
        _simulation = new WaveSimulation(goodUnits, _encounters.Select(encounter => encounter.Creatures).ToArray(), CreateCreature);
        _inventoryPresenter = new InventoryPresenter(_inventory, _inventoryPanel);
        _characterSheetPresenter = new CharacterSheetPresenter(_characterSheetEntries, _inventoryPanel);
        foreach (ConsumableRecipe recipe in _startingConsumables)
        {
            if (!_inventory.Add(recipe.Create()))
                Debug.LogWarning($"Inventory is full; could not add {recipe.name}.");
        }
        foreach (EquipmentRecipe recipe in _startingEquipment)
        {
            if (!_inventory.Add(recipe.Create()))
                Debug.LogWarning($"Inventory is full; could not add {recipe.name}.");
        }
    }

    private void OnEnable()
    {
        _inventoryPresenter?.Enable();
        _characterSheetPresenter?.Enable();
    }

    private void OnDisable()
    {
        _inventoryPresenter?.Disable();
        _characterSheetPresenter?.Disable();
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

            WeaponRecipe weaponRecipe = _weaponContainer.Get(ClassWeapons.Get(c)).ToList().RandomElement();
            Weapon weapon = weaponRecipe.Create();
            
            IAbility ability = c switch
            {
                Class.Healer => _healRecipe.Create(),
                _ => new WeaponHit(weapon)
            };

            Unit unit = new(
                alignment: Alignment.Good,
                position: new Vector2(Random.Range(-10f, -4f), Random.Range(-4f, 3f)),
                ability, targetStrategy);

            Sprite portrait = _characterSprites.Get(c);
            Sprite abilityIcon = c == Class.Healer ? _healRecipe.Sprite : weaponRecipe.Icon;
            var member = new Member(unit, new Inventory(4)) { Name = c.ToString() };
            _roster.Units.Add(member);
            _characterSheetEntries.Add(new CharacterSheetEntry(member, portrait, abilityIcon));
            Present(unit, portrait, weaponRecipe.Icon);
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
