using System.Collections.Generic;
using System.Linq;
using Domain.Combat;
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
    private PanelRenderer _lootTablePanel;
    private Button _lootTableButton;
    private VisualElement _lootTableSlots;
    private bool _lootTableSpawnedForWave;
    private bool _lootTableExpanded;

    [SerializeField] [Range(1f, 5f)] private float _simulationSpeed = 1f;

    [SerializeField] private CharacterSprites _characterSprites;
    [SerializeField] private CreatureSprites _creatureSprites;
    [SerializeField] private WeaponContainer _weaponContainer;
    [SerializeField] private WeaponRecipe _creatureWeapon;
    [SerializeField] private HealRecipe _healRecipe;
    [SerializeField] private BoltRecipe _fireboltRecipe;
    [SerializeField] private AbilityContainer _abilityContainer;
    
    [SerializeField] private UnitPresentation _unitPresentation;
    [SerializeField] private Encounter[] _encounters;

    [SerializeField] private PanelRenderer _inventoryPanel;
    [SerializeField] private PanelRenderer _lootTablePanelPrefab;
    [SerializeField] private VisualTreeAsset _characterSheetTemplate;
    [SerializeField] private ConsumableRecipe[] _startingConsumables;
    [SerializeField] private EquipmentRecipe[] _startingEquipment;
    private InventoryDragCoordinator _dragCoordinator;
    private InventoryPresenter _lootPresenter;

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
        _dragCoordinator = new InventoryDragCoordinator();
        _inventoryPresenter = new InventoryPresenter(_inventory, _inventoryPanel, _dragCoordinator);
        _characterSheetPresenter = new CharacterSheetPresenter(characterSheetEntries, _inventoryPanel,
            _characterSheetTemplate, _dragCoordinator);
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
        ClearLootTable();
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
        ClearLootTable();
        _lootTableSpawnedForWave = false;
        _simulation.StartNextEncounter();
        _nextWaveButton.SetEnabled(_simulation.CanStartNextEncounter);
    }

    private void SpawnLootTable(Vector2 position)
    {
        _lootTableSpawnedForWave = true;
        if (_lootTablePanelPrefab == null)
        {
            Debug.LogError("Loot table panel prefab is not assigned.");
            return;
        }

        _lootTablePanel = Instantiate(
            _lootTablePanelPrefab,
            new Vector3(position.x, position.y, 0f),
            Quaternion.identity);

        Inventory lootInventory = new(4);
        _lootPresenter = new(lootInventory, _lootTablePanel, _dragCoordinator);
        _lootPresenter.Enable();
        lootInventory.Add(_weaponContainer.WeaponRecipes.RandomElement().Create());
        
        _lootTablePanel.gameObject.SetActive(false);
        _lootTablePanel.RegisterUIReloadCallback(OnLootTableUIReloaded);
        _lootTablePanel.gameObject.SetActive(true);
    }

    private void OnLootTableUIReloaded(PanelRenderer renderer, VisualElement root, int version)
    {
        if (_lootTableButton != null)
            _lootTableButton.clicked -= ToggleLootTable;

        _lootTableButton = root.Q<Button>("LootTableButton");
        _lootTableSlots = root.Q<VisualElement>("LootTablePanel");
        if (_lootTableButton == null || _lootTableSlots == null)
        {
            Debug.LogError("Loot table button or slots panel were not found.");
            return;
        }

        _lootTableExpanded = false;
        _lootTableSlots.style.display = DisplayStyle.None;
        _lootTableButton.clicked += ToggleLootTable;
    }

    private void ToggleLootTable()
    {
        _lootTableExpanded = !_lootTableExpanded;
        _lootTableSlots.style.display = _lootTableExpanded ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void ClearLootTable()
    {
        _lootPresenter?.Disable();
        
        if (_lootTableButton != null)
            _lootTableButton.clicked -= ToggleLootTable;
        _lootTableButton = null;
        _lootTableSlots = null;

        if (_lootTablePanel == null) return;
        _lootTablePanel.UnregisterUIReloadCallback(OnLootTableUIReloaded);
        Destroy(_lootTablePanel.gameObject);
        _lootTablePanel = null;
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
            new Vector2(Random.Range(4f, 10f), Random.Range(-4f, 2f)),
            _creatureWeapon.Create());
    }

    private void OnCreatureSpawned(CreatureType creatureType, Unit unit) =>
        _unitViews.Present(unit, _creatureSprites.Get(creatureType), _creatureWeapon.Icon);

    private void Update()
    {
        if (_simulation.Outcome != WaveOutcome.InProgress) return;

        _simulation.Update(Time.deltaTime * _simulationSpeed);
        Unit lastDeadEnemy = _unitViews.RemoveDeadUnits();
        if (!_lootTableSpawnedForWave && lastDeadEnemy != null && _simulation.Units.All(unit => unit.Alignment != Alignment.Evil))
        {
            SpawnLootTable(lastDeadEnemy.Position);
            _nextWaveButton?.SetEnabled(_simulation.CanStartNextEncounter);
        }

        if (_simulation.Outcome != WaveOutcome.InProgress)
        {
            _nextWaveButton?.SetEnabled(false);
            Debug.Log(_simulation.Outcome == WaveOutcome.Victory ? "All waves defeated!" : "All good units defeated.");
        }
    }
}
