using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using BattleSimulation;
using Simulation;
using Simulation.Abilities;
using Simulation.Models;
using Simulation.Models.Enums;
using UnityEngine;

public class BattleSimulationTests
{
    [Test]
    public void StrongMeleeBeatsWeakMelee()
    {
        Context context = new([
            UnitFactory.CreateStrongMelee(Alignment.Good, new Vector2(0, 0)),
            UnitFactory.CreateWeakMelee(Alignment.Evil, new Vector2(5, 5))
        ]);
        Simulation.BattleSimulation battleSimulation = new(context);

        for (int i = 0; i < 1000; i++)
        {
            battleSimulation.Update(0.1f);
            // context.Units.ForEach(u => Debug.Log($"Unit {u.Alignment} has {u.Health} health and {u.Position}"));
        }

        Assert.That(context.Units.Count, Is.EqualTo(1));
    }

    [Test]
    public void LargeSimulation()
    {
        List<Unit> units = new();

        for (int i = 0; i < 100; i++)
        {
            Alignment alignment = Random.value < .5f ? Alignment.Good : Alignment.Evil;
            Vector2 position = Random.insideUnitCircle * 5;
            Unit unit = Random.value < .5f
                ? UnitFactory.CreateStrongMelee(alignment, position)
                : UnitFactory.CreateWeakMelee(alignment, position);
            units.Add(unit);
        }

        Context context = new(units);

        Simulation.BattleSimulation battleSimulation = new(context);

        Debug.Log(
            $"Initial unit count: \nGood: {context.Units.Count(u => u.Alignment == Alignment.Good)} \nEvil: {context.Units.Count(u => u.Alignment == Alignment.Evil)}");

        for (int j = 0; j < 100; j++)
        {
            for (int i = 0; i < 10; i++)
            {
                battleSimulation.Update(0.1f);
            }

            if (j == 95)
            {
                Debug.Log("Debug 95");
            }

            Debug.Log($"Unit count: \nGood: {context.Units.Count(u => u.Alignment == Alignment.Good)} \nEvil: {context.Units.Count(u => u.Alignment == Alignment.Evil)}");
        }
    }
}