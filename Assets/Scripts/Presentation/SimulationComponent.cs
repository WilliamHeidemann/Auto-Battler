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
    private const float LootButtonHalfSize = 32f;

    private DungeonRunner _runner;
    private readonly Inventory _inventory = new(15);
    private readonly Roster _roster = new();
    private readonly Dictionary<Unit, Sprite> _creaturePortraits = new();
    private InventoryPresenter _inventoryPresenter;
    private CharacterSheetPresenter _characterSheetPresenter;
    private UnitViewRegistry _unitViews;
    private Button _nextWaveButton;
    private VisualElement _lootTableRoot;
    private Button _lootTableButton;
    private VisualElement _lootTableSlots;
    private InventoryElement _lootTableInventory;
    private bool _lootTableExpanded;
    private bool _missingLootCameraLogged;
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
    [SerializeField] private VisualTreeAsset _characterSheetTemplate;
    [SerializeField] private ConsumableRecipe[] _startingConsumables;
    [SerializeField] private EquipmentRecipe[] _startingEquipment;
    private InventoryDragCoordinator _dragCoordinator;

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
    }

    private void OnDisable()
    {
        _inventoryPresenter?.Disable();
        _characterSheetPresenter?.Disable();
        _inventoryPanel.UnregisterUIReloadCallback(OnUIReloaded);
        if (_nextWaveButton != null)
            _nextWaveButton.clicked -= StartNextWave;
        _nextWaveButton = null;
        UnbindLootTable();
        _lootTableRoot = null;
        _lootTableButton = null;
        _lootTableSlots = null;
        _lootTableInventory = null;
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
        UnbindLootTable();
        _lootTableRoot = root.Q<VisualElement>("LootTableRoot");
        _lootTableButton = _lootTableRoot?.Q<Button>("LootTableButton");
        _lootTableSlots = _lootTableRoot?.Q<VisualElement>("LootTablePanel");
        _lootTableInventory = _lootTableRoot?.Q<VisualElement>("InventoryRoot")?.Q<InventoryElement>();
        if (_lootTableRoot == null || _lootTableButton == null ||
            _lootTableSlots == null || _lootTableInventory == null)
        {
            Debug.LogError("Loot table elements were not found in the overlay panel.");
        }
        else
        {
            _lootTableRoot.style.display = DisplayStyle.None;
            if (_lootInventory != null)
                BindLootTable();
        }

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

    private void BindLootTable()
    {
        if (_lootTableRoot == null || _lootTableButton == null ||
            _lootTableSlots == null || _lootTableInventory == null)
            return;

        _dragCoordinator.Bind(_lootTableInventory, _lootInventory);
        _lootInventory.Changed += RefreshLootTable;
        _lootTableButton.clicked += ToggleLootTable;
        _lootTableSlots.style.display = _lootTableExpanded ? DisplayStyle.Flex : DisplayStyle.None;
        _lootTableRoot.style.display = DisplayStyle.Flex;
        RefreshLootTable();
        PositionLootTable();
    }

    private void RefreshLootTable()
    {
        InventoryPresenter.RefreshSlots(_lootTableInventory, _lootInventory);
    }

    private void ToggleLootTable()
    {
        _lootTableExpanded = !_lootTableExpanded;
        if (!_lootTableExpanded)
            _lootTableInventory.CancelDrag();
        _lootTableSlots.style.display = _lootTableExpanded ? DisplayStyle.Flex : DisplayStyle.None;
    }

    private void ClearLootTable()
    {
        UnbindLootTable();
        _lootInventory = null;
        _lootTableExpanded = false;
    }

    private void UnbindLootTable()
    {
        if (_lootInventory != null && _lootTableInventory != null)
        {
            _lootInventory.Changed -= RefreshLootTable;
            _dragCoordinator.Unbind(_lootTableInventory);
        }
        if (_lootTableButton != null)
            _lootTableButton.clicked -= ToggleLootTable;
        if (_lootTableRoot != null)
            _lootTableRoot.style.display = DisplayStyle.None;
    }

    private void PositionLootTable()
    {
        if (_lootInventory == null || _lootTableInventory == null || _lootTableRoot?.panel == null)
            return;

        Camera camera = Camera.main;
        if (camera == null)
        {
            if (!_missingLootCameraLogged)
                Debug.LogError("A main camera is required to position the loot table.");
            _missingLootCameraLogged = true;
            _lootTableInventory.CancelDrag();
            _lootTableRoot.style.visibility = Visibility.Hidden;
            return;
        }

        _missingLootCameraLogged = false;
        Vector3 screen = camera.WorldToScreenPoint(new Vector3(_lootPosition.x, _lootPosition.y, 0f));
        if (screen.z <= 0f)
        {
            _lootTableInventory.CancelDrag();
            _lootTableRoot.style.visibility = Visibility.Hidden;
            return;
        }

        Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(_lootTableRoot.panel,
            new Vector2(screen.x, Screen.height - screen.y));
        Vector2 localPosition = _lootTableRoot.parent.WorldToLocal(panelPosition);
        _lootTableRoot.style.left = localPosition.x - LootButtonHalfSize;
        _lootTableRoot.style.top = localPosition.y - LootButtonHalfSize;
        _lootTableRoot.style.visibility = Visibility.Visible;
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
            BindLootTable();
    }

    private void OnEncounterLost()
    {
        _canStartNextEncounter = false;
        _nextWaveButton?.SetEnabled(false);
        Debug.Log("All good units defeated.");
    }

    private void OnDungeonWon() => Debug.Log("All waves defeated!");

    private void Update() => _runner.Update(Time.deltaTime * _simulationSpeed);

    private void LateUpdate() => PositionLootTable();
}
