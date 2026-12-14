using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Simulation.Abilities;
using Simulation.Models.Enums;
using Simulation.Strategies;
using UnityEngine;

namespace Simulation.Models;

public class Unit(
    int health,
    Alignment alignment,
    Vector2 position,
    float moveSpeed,
    IActStrategy actStrategy,
    Class @class)
{
    public int Health { get; private set; } = health;
    public Alignment Alignment { get; } = alignment;
    public Vector2 Position { get; private set; } = position;
    public float MoveSpeed { get; } = moveSpeed;
    public IActStrategy ActStrategy { get; } = actStrategy;
    public Class Class { get; } = @class;
    public List<ICooldownAbility> Abilities { get; } = [];

    public void ChangePosition(Vector2 delta)
    {
        Position += delta;
    }

    public void ChangeHealth(int delta)
    {
        Health += delta;
    }
    
    [CanBeNull]
    public Unit Closest(IEnumerable<Unit> units)
    {
        return units.MinBy(u => Vector2.SqrMagnitude(Position - u.Position));
    }

    public Vector2 DistanceTo(Unit other)
    {
        return other.Position - Position;
    }

    public bool InRange(Unit target, float range)
    {
        return DistanceTo(target).magnitude <= range;
    }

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
}