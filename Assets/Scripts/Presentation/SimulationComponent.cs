using System;
using System.Collections.Generic;
using BattleSimulation;
using UnityEngine;

namespace Presentation;

public class SimulationComponent : MonoBehaviour
{
    private Simulation _simulation;

    [SerializeField] private UnitPresentation _unit1;
    [SerializeField] private UnitPresentation _unit2;

    private void Awake()
    {
        Unit weakMelee = UnitFactory.CreateWeakMelee(Alignment.Evil, new Vector2(2, 2));
        Unit strongMelee = UnitFactory.CreateStrongMelee(Alignment.Good, new Vector2(-2, -2));
        _unit1.Unit = weakMelee;
        _unit2.Unit = strongMelee;

        List<Unit> units =
        [
            weakMelee,
            strongMelee
        ];
        Context context = new(units);
        _simulation = new Simulation(context);
    }

    private void Update()
    {
        _simulation.Update(Time.deltaTime);
    }
}