using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Core;
using Domain.Models;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using UnityEngine;

namespace Domain.Combat;

public class Encounter
{
    public required List<Unit> Enemies { get; init; }
    public required Inventory Loot { get; init; }
}

public class Dungeon
{
    public required Queue<Encounter> Encounters { get; init; }
}

public class DungeonRunner
{
    private readonly Dungeon _dungeon;
    private readonly Roster _roster;
    private Simulation _simulation;
    private Encounter _current;

    public event Action<Inventory> OnEncounterWon;
    public event Action OnEncounterLost;
    public event Action OnDungeonWon;

    public DungeonRunner(Dungeon dungeon, Roster roster)
    {
        if (dungeon.Encounters.Count == 0) throw new ArgumentException("no encounters in the dungeon");
        _dungeon = dungeon;
        _roster = roster;

        StartNextEncounter();
    }

    public void Update(float deltaTime)
    {
        if (_simulation.IsOver)
        {
            return;
        }
        
        _simulation.Update(deltaTime);

        if (_simulation.IsOver)
        {
            if (_simulation.Units.AllEqual(u => u.Alignment == Alignment.Good))
            {
                OnEncounterWon?.Invoke(_current.Loot);

                if (_dungeon.Encounters.Count == 0)
                {
                    OnDungeonWon?.Invoke();
                }
            }
            else
            {
                OnEncounterLost?.Invoke();
            }
        }
    }

    public void StartNextEncounter()
    {
        if (_simulation is { IsOver: false })
        {
            Debug.LogWarning($"{nameof(Simulation)} is still in progress.");
        }
        
        if (_dungeon.Encounters.TryDequeue(out Encounter encounter))
        {
            _current = encounter;
            List<Unit> units = [.. encounter.Enemies, .. _roster.Characters.Select(c => c.Unit)];
            _simulation = new Simulation(units);
        }
        else
        {
            Debug.LogWarning($"DungeonRunner {_dungeon} has no more encounters.");
        }
    }
}