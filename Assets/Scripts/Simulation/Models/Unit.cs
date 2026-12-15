using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Simulation.Abilities;
using Simulation.Helpers;
using Simulation.Models.Enums;
using Simulation.TargetStrategies;
using UnityEngine;

namespace Simulation.Models;

public class Unit(
    Alignment alignment,
    Vector2 position,
    Class @class,
    IAbility ability,
    ITargetStrategy targetStrategy)
{
    public Health Health { get; } = new(100);
    public Alignment Alignment { get; } = alignment;
    public Vector2 Position { get; private set; } = position;
    public float MoveSpeed { get; } = 3f + Random.Range(-1f, 1f);
    public Class Class { get; } = @class;
    public IAbility Ability { get; } = ability;
    public ITargetStrategy TargetStrategy { get; } = targetStrategy;

    public void ChangePosition(Vector2 delta) => Position += delta;
    public void ChangeHealth(int delta) => Health.ChangeHealth(delta);
    
    [CanBeNull]
    public Unit Closest(IEnumerable<Unit> units) => units.MinBy(u => Vector2.SqrMagnitude(Position - u.Position));
    public Vector2 DistanceTo(Unit other) => other.Position - Position;
    public bool InRange(Unit target, float range) => DistanceTo(target).magnitude <= range;

    public void Move(Vector2 target, float deltaTime)
    {
        Vector2 delta = target - Position;
        const float threshold = 1f;
        if (delta.magnitude < threshold)
        {
            return;
        }

        Vector2 toMove = delta.normalized * (MoveSpeed * deltaTime);
        ChangePosition(toMove);
    }

    public void Update(float deltaTime, Context context)
    {
        Ability.Update(deltaTime);

        Unit target = TargetStrategy.Find(this, context);

        if (target == null)
        {
            return;
        }
        
        if (!InRange(target, Ability.Range))
        {
            Move(target.Position, context.DeltaTime);
        }
            
        if (Ability.IsReady(this, target, out IReadyAbility readyAbility))
        {
            readyAbility.Activate();
            Ability.Reset();
        }
    }
}