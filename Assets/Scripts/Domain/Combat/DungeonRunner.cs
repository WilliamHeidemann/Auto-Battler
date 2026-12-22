using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Core;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Domain.Combat;

public class DungeonRunner(Dungeon dungeon, Roster roster)
{
    private enum RunnerState
    {
        Ready,
        Fighting,
        BetweenEncounters,
        Won,
        Lost
    }

    private Simulation _simulation;
    private Encounter _current;
    private RunnerState _state;
    private readonly Dictionary<Unit, float> _deathTimes = new();

    public event Action<Encounter> OnEncounterStarted;
    public event Action<Unit> OnUnitDied;
    public event Action<EncounterReward> OnEncounterWon;
    public event Action OnEncounterLost;
    public event Action OnDungeonWon;

    public void Update(float deltaTime)
    {
        if (_state != RunnerState.Fighting) return;

        RecordDeaths();
        if (!_simulation.IsOver)
            _simulation.Update(deltaTime);
        RecordDeaths();

        if (!_simulation.IsOver) return;

        if (!_simulation.Units.Any(unit => unit.Alignment == Alignment.Good && unit.Health.IsAlive))
        {
            _state = RunnerState.Lost;
            OnEncounterLost?.Invoke();
            return;
        }
        
        Inventory loot = new(4);
        loot.Add(_current.LootCandidates.RandomElement());
        
        Vector2 lootPosition = _deathTimes
            .Where(entry => entry.Key.Alignment == Alignment.Evil && entry.Key.Health.IsDead)
            .OrderBy(entry => entry.Value)
            .Select(entry => entry.Key.Position)
            .LastOrDefault();
        
        bool hasNextEncounter = dungeon.Encounters.Count > 0;
        _state = hasNextEncounter ? RunnerState.BetweenEncounters : RunnerState.Won;
        
        OnEncounterWon?.Invoke(new EncounterReward(loot, lootPosition, hasNextEncounter));
        if (!hasNextEncounter)
            OnDungeonWon?.Invoke();
    }

    public void StartNextEncounter()
    {
        if (_state != RunnerState.Ready && _state != RunnerState.BetweenEncounters)
        {
            Debug.LogWarning("Cannot start an encounter in the current dungeon state.");
            return;
        }

        if (!dungeon.Encounters.TryDequeue(out _current))
        {
            Debug.LogWarning("Dungeon has no more encounters.");
            return;
        }

        List<Unit> party = roster.Characters.Select(character => character.Unit)
            .Where(unit => unit.Health.IsAlive).ToList();
        List<Unit> units = [.. _current.Enemies, .. party];
        _simulation = new Simulation(units);
        _deathTimes.Clear();
        _state = RunnerState.Fighting;
        OnEncounterStarted?.Invoke(_current);
    }

    private void RecordDeaths()
    {
        foreach (Unit unit in _simulation.Units)
        {
            if (!unit.Health.IsDead || _deathTimes.ContainsKey(unit)) continue;
            _deathTimes.Add(unit, _simulation.Time);
            OnUnitDied?.Invoke(unit);
        }
    }
}