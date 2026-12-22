using System.Collections.Generic;
using System.Linq;
using Domain.Combat;
using Domain.Core;
using Domain.Models;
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
    private DungeonRunner _runner;
    private readonly Inventory _inventory = new(15);
    private readonly Roster _roster = new();
    private readonly Dictionary<Unit, Sprite> _creaturePortraits = new();
    private InventoryPresenter _inventoryPresenter;
    private CharacterSheetPresenter _characterSheetPresenter;
    private UnitViewRegistry _unitViews;
    private Button _nextWaveButton;
    private PanelRenderer _lootTablePanel;
    private Button _lootTableButton;
    private VisualElement _lootTableSlots;
    private bool _lootTableExpanded;
    private bool _canStartNextEncounter;
    private Inventory _lootInventory;
    private Vector2 _lootPosition;

    [SerializeField] [Range(1f, 15f)] private float _simulationSpeed = 1f;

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

        List<CharacterSheetEntry> characterSheetEntries = party
            .Select(member => new CharacterSheetEntry(member.Character, member.Portrait, member.AbilityIcon))
            .ToList();
        _dragCoordinator = new InventoryDragCoordinator();
        _inventoryPresenter = new InventoryPresenter(_inventory, _inventoryPanel, _dragCoordinator);
        _characterSheetPresenter = new CharacterSheetPresenter(characterSheetEntries, _inventoryPanel,
            _characterSheetTemplate, _dragCoordinator);
        AddStartingItems();

        var dungeon = new Dungeon
        {
            Encounters = new Queue<Domain.Combat.Encounter>(_encounters.Select(CreateEncounter))
        };
        _runner = new DungeonRunner(dungeon, _roster);
        _runner.OnEncounterStarted += OnEncounterStarted;
        _runner.OnUnitDied += _unitViews.Remove;
        _runner.OnEncounterWon += OnEncounterWon;
        _runner.OnEncounterLost += OnEncounterLost;
        _runner.OnDungeonWon += OnDungeonWon;
        _runner.StartNextEncounter();
    }

    private void OnEnable()
    {
        _inventoryPresenter?.Enable();
        _characterSheetPresenter?.Enable();
        _inventoryPanel.RegisterUIReloadCallback(OnUIReloaded);
        if (_lootInventory != null)
            SpawnLootTable(_lootInventory, _lootPosition);
    }

    private void OnDisable()
    {
        _inventoryPresenter?.Disable();
        _characterSheetPresenter?.Disable();
        _inventoryPanel.UnregisterUIReloadCallback(OnUIReloaded);
        if (_nextWaveButton != null)
            _nextWaveButton.clicked -= StartNextWave;
        _nextWaveButton = null;
        DestroyLootTableView();
    }

    private void OnDestroy()
    {
        if (_runner == null) return;
        _runner.OnEncounterStarted -= OnEncounterStarted;
        _runner.OnUnitDied -= _unitViews.Remove;
        _runner.OnEncounterWon -= OnEncounterWon;
        _runner.OnEncounterLost -= OnEncounterLost;
        _runner.OnDungeonWon -= OnDungeonWon;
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
        _nextWaveButton.SetEnabled(_canStartNextEncounter);
    }

    private void StartNextWave()
    {
        _runner.StartNextEncounter();
    }

    private void SpawnLootTable(Inventory lootInventory, Vector2 position)
    {
        if (_lootTablePanelPrefab == null)
        {
            Debug.LogError("Loot table panel prefab is not assigned.");
            return;
        }

        _lootTablePanel = Instantiate(
            _lootTablePanelPrefab,
            new Vector3(position.x, position.y, 0f),
            Quaternion.identity);

        _lootPresenter = new(lootInventory, _lootTablePanel, _dragCoordinator);
        _lootPresenter.Enable();
        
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
        DestroyLootTableView();
        _lootInventory = null;
    }

    private void DestroyLootTableView()
    {
        _lootPresenter?.Disable();
        _lootPresenter = null;
        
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

    private Domain.Combat.Encounter CreateEncounter(Encounter authoredEncounter)
    {
        var enemies = new List<Unit>();
        foreach (var creatureType in authoredEncounter.Creatures)
        {
            Unit unit = CreatureUnit.Create(_creatureWeapon.Create());
            enemies.Add(unit);
            _creaturePortraits.Add(unit, _creatureSprites.Get(creatureType));
        }

        return new Domain.Combat.Encounter
        {
            Enemies = enemies,
            LootCandidates = _weaponContainer.WeaponRecipes.Select(recipe => recipe.Create()).ToList()
        };
    }

    private void OnEncounterStarted(Domain.Combat.Encounter encounter)
    {
        ClearLootTable();
        _canStartNextEncounter = false;
        _nextWaveButton?.SetEnabled(false);
        foreach (Unit enemy in encounter.Enemies)
            _unitViews.Present(enemy, _creaturePortraits[enemy], _creatureWeapon.Icon);
    }

    private void OnEncounterWon(EncounterReward reward)
    {
        _lootInventory = reward.Loot;
        _lootPosition = reward.Position;
        _canStartNextEncounter = reward.HasNextEncounter;
        _nextWaveButton?.SetEnabled(_canStartNextEncounter);
        if (isActiveAndEnabled)
            SpawnLootTable(_lootInventory, _lootPosition);
    }

    private void OnEncounterLost()
    {
        _canStartNextEncounter = false;
        _nextWaveButton?.SetEnabled(false);
        Debug.Log("All good units defeated.");
    }

    private void OnDungeonWon() => Debug.Log("All waves defeated!");

    private void Update() => _runner.Update(Time.deltaTime * _simulationSpeed);
}
