using System.Collections.Generic;
using System.Linq;
using Domain.Combat;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using Presentation.Containers;
using Presentation.Recipes;
using Presentation.Recipes.AbilityRecipes;
using Presentation.UIToolkit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation;

public class SimulationComponent : MonoBehaviour
{
    private WaveSimulation _simulation;
    private readonly Inventory _inventory = new(15);
    private readonly Roster _roster = new();
    private InventoryPresenter _inventoryPresenter;
    private CharacterSheetPresenter _characterSheetPresenter;
    private UnitViewRegistry _unitViews;
    private Button _nextWaveButton;

    [SerializeField] [Range(1f, 5f)] private float _simulationSpeed = 1f;

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private CreatureSprites _creatureSprites;
    [SerializeField] private WeaponContainer _weaponContainer;
    [SerializeField] private WeaponRecipe _creatureWeapon;
    [SerializeField] private HealRecipe _healRecipe;
    [SerializeField] private BoltRecipe _fireboltRecipe;
    [SerializeField] private UnitPresentation _unitPresentation;
    [SerializeField] private Encounter[] _encounters;

    [SerializeField] private PanelRenderer _inventoryPanel;
    [SerializeField] private VisualTreeAsset _characterSheetTemplate;
    [SerializeField] private ConsumableRecipe[] _startingConsumables;
    [SerializeField] private EquipmentRecipe[] _startingEquipment;

    private void Awake()
    {
        _unitViews = new UnitViewRegistry(_unitPresentation);
        List<PartyMemberSetup> party = new PartyFactory(
            _characterSprites,
            _weaponContainer,
            _healRecipe,
            _fireboltRecipe).Create(_roster);

        foreach (PartyMemberSetup member in party)
            _unitViews.Present(member.Character.Unit, member.Portrait, member.WeaponIcon);

        List<Unit> goodUnits = party.Select(member => member.Character.Unit).ToList();
        _simulation = new WaveSimulation(
            goodUnits,
            _encounters.Select(encounter => encounter.Creatures).ToArray(),
            CreateCreature,
            OnCreatureSpawned);

        List<CharacterSheetEntry> characterSheetEntries = party
            .Select(member => new CharacterSheetEntry(member.Character, member.Portrait, member.AbilityIcon))
            .ToList();
        var dragCoordinator = new InventoryDragCoordinator();
        _inventoryPresenter = new InventoryPresenter(_inventory, _inventoryPanel, dragCoordinator);
        _characterSheetPresenter = new CharacterSheetPresenter(characterSheetEntries, _inventoryPanel,
            _characterSheetTemplate, dragCoordinator);
        AddStartingItems();
    }

    private void OnEnable()
    {
        _inventoryPresenter?.Enable();
        _characterSheetPresenter?.Enable();
        _inventoryPanel.RegisterUIReloadCallback(OnUIReloaded);
    }

    private void OnDisable()
    {
        _inventoryPresenter?.Disable();
        _characterSheetPresenter?.Disable();
        _inventoryPanel.UnregisterUIReloadCallback(OnUIReloaded);
        if (_nextWaveButton != null)
            _nextWaveButton.clicked -= StartNextWave;
        _nextWaveButton = null;
    }

    private void OnUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        if (_nextWaveButton != null)
            _nextWaveButton.clicked -= StartNextWave;
        _nextWaveButton = root.Q<Button>("NextWave");
        if (_nextWaveButton == null)
        {
            Debug.LogError("NextWave button was not found in the overlay panel.");
            return;
        }

        _nextWaveButton.clicked += StartNextWave;
        _nextWaveButton.SetEnabled(_simulation.CanStartNextEncounter);
    }

    private void StartNextWave()
    {
        _simulation.StartNextEncounter();
        _nextWaveButton.SetEnabled(_simulation.CanStartNextEncounter);
    }

    private void AddStartingItems()
    {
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

    private Unit CreateCreature(CreatureType creatureType)
    {
        return CreatureUnit.Create(
            new Vector2(Random.Range(4f, 10f), Random.Range(-4f, 3f)),
            _creatureWeapon.Create());
    }

    private void OnCreatureSpawned(CreatureType creatureType, Unit unit) =>
        _unitViews.Present(unit, _creatureSprites.Get(creatureType), _creatureWeapon.Icon);

    private void Update()
    {
        if (_simulation.Outcome != WaveOutcome.InProgress) return;

        _simulation.Update(Time.deltaTime * _simulationSpeed);
        _unitViews.RemoveDeadUnits();

        if (_simulation.Outcome != WaveOutcome.InProgress)
        {
            _nextWaveButton?.SetEnabled(false);
            Debug.Log(_simulation.Outcome == WaveOutcome.Victory ? "All waves defeated!" : "All good units defeated.");
        }
    }
}
