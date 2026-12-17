using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Models;
using Domain.Models.Enums;

namespace Domain.Combat;

public enum WaveOutcome
{
    InProgress,
    Victory,
    Defeat
}

public class WaveSimulation
{
    public int EncounterCount { get; }

    private readonly CreatureType[][] _encounters;
    private readonly Func<CreatureType, Unit> _createCreature;
    private readonly Action<CreatureType, Unit> _onCreatureSpawned;
    private Context _context;
    private Simulation _simulation;

    public WaveOutcome Outcome { get; private set; }
    public int EncounterNumber { get; private set; }
    public IReadOnlyList<Unit> Units => _context.Units;
    public bool CanStartNextEncounter =>
        Outcome == WaveOutcome.InProgress && EncounterNumber < EncounterCount && _simulation.IsOver;

    public WaveSimulation(
        IEnumerable<Unit> goodUnits,
        IReadOnlyList<CreatureType[]> encounters,
        Func<CreatureType, Unit> createCreature,
        Action<CreatureType, Unit> onCreatureSpawned = null)
    {
        _createCreature = createCreature;
        _onCreatureSpawned = onCreatureSpawned;
        EncounterCount = encounters.Count;
        _encounters = encounters.ToArray();

        _context = new Context(goodUnits.ToList());
        _simulation = new Simulation(_context);
        StartNextEncounter();
    }

    public void Update(float deltaTime)
    {
        if (Outcome != WaveOutcome.InProgress) return;

        _simulation.Update(deltaTime);
        if (!_simulation.IsOver) return;

        List<Unit> survivors = _context.Units.Where(unit => unit.Alignment == Alignment.Good).ToList();
        if (survivors.Count == 0)
        {
            Outcome = WaveOutcome.Defeat;
        }
        else if (EncounterNumber == EncounterCount)
        {
            Outcome = WaveOutcome.Victory;
        }
    }

    public void StartNextEncounter()
    {
        if (!CanStartNextEncounter) return;

        foreach (CreatureType creatureType in _encounters[EncounterNumber])
        {
            Unit creature = _createCreature(creatureType);
            _context.Units.Add(creature);
            _onCreatureSpawned?.Invoke(creatureType, creature);
        }

        EncounterNumber++;
    }
}
