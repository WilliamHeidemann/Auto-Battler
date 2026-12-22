using System.Collections.Generic;
using System.Linq;
using Domain.Combat;
using Domain.Combat.Abilities;
using Domain.Combat.Helpers;
using Domain.Combat.TargetStrategies;
using Domain.Core;
using Domain.Models.Enums;
using Domain.Models.InventoryModels;
using JetBrains.Annotations;
using UnityEngine;

namespace Domain.Models;

public class Unit
{
    public Unit(Alignment alignment,
        Vector2 position,
        ITargetStrategy targetStrategy,
        Stats baseStats)
    {
        Alignment = alignment;
        Position = position;
        TargetStrategy = targetStrategy;
        BaseStats = baseStats;
        Health = new Health(GetMaxHealth);
    }

    public Health Health { get; }
    public Stats BaseStats { get; }
    public Alignment Alignment { get; }
    public Vector2 Position { get; private set; }
    public float MoveSpeed { get; } = 3f + Random.Range(-1f, 1f);
    public AutoAttack AutoAttack { get; } = new();
    [CanBeNull] public IAbility Ability1 { get; set; }
    [CanBeNull] public IAbility Ability2 { get; set; }
    [CanBeNull] public IAbility Ability3 { get; set; }
    public ITargetStrategy TargetStrategy { get; }
    public UnitInventory Inventory { get; } = new();

    public void ChangePosition(Vector2 delta) => Position += delta;
    public void ChangeHealth(int delta) => Health.ChangeHealth(delta);
    
    [CanBeNull]
    public Unit Closest(IEnumerable<Unit> units) => units.MinBy(u => Vector2.SqrMagnitude(Position - u.Position));
    public Vector2 DistanceTo(Unit other) => other.Position - Position;
    public bool InRange(Unit target, float range) => DistanceTo(target).magnitude <= range;
    private int GetMaxHealth()
    {
        var stamina = BaseStats.Stamina + Inventory.Content.Equipment.Select(e => e.Stats.Stamina).Sum();
        return stamina * 10;
    }
    public void Move(Vector2 target, float threshold, float deltaTime)
    {
        Vector2 delta = target - Position;
        if (delta.magnitude < threshold)
        {
            return;
        }

        Vector2 toMove = delta.normalized * (MoveSpeed * deltaTime);
        ChangePosition(toMove);
    }

    public void Update(Simulation simulation)
    {
        IAbility ability = DecideAbility(simulation);
        
        if (ability != null)
        {
            ability.Update(simulation.DeltaTime);

            Unit target = TargetStrategy.Find(this, simulation);

            if (target == null)
            {
                return;
            }

            if (!InRange(target, ability.Range))
            {
                Move(target.Position, ability.Range, simulation.DeltaTime);
            }

            if (ability.IsReady(this, target, out IReadyAbility readyAbility))
            {
                readyAbility.Activate();
                ability.Reset();
            }
        }
        else if (Inventory.HasWeapon(out Weapon weapon) && weapon.WeaponType != WeaponType.Staff)
        {
            Unit target = TargetStrategy.Find(this, simulation);

            if (target == null)
            {
                return;
            }
            
            if (!InRange(target, weapon.Range))
            {
                Move(target.Position, weapon.Range, simulation.DeltaTime);
            }
            
            TryAutoAttack(simulation);
        } 
    }

    [CanBeNull]
    private IAbility DecideAbility(Simulation simulation)
    {
        List<IAbility> abilities = [];
        if (Ability1 != null) abilities.Add(Ability1);
        if (Ability2 != null) abilities.Add(Ability2);
        if (Ability3 != null) abilities.Add(Ability3);
        if (abilities.Count == 0) return null;

        return abilities.ToList().RandomElement();
    }

    private void TryAutoAttack(Simulation simulation)
    {
        if (Inventory.HasWeapon(out Weapon weapon))
        {
            weapon.Cooldown.Update(simulation.DeltaTime);
            if (AutoAttack.IsReady(this, TargetStrategy.Find(this, simulation), out IReadyAbility hit))
            {
                hit.Activate();
                weapon.Cooldown.Reset();
            }
        }
    }
}