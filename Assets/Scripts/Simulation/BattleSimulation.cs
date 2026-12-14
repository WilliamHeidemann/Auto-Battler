using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

namespace BattleSimulation;

public class Simulation(Context context)
{
    public void Update(float deltaTime)
    {
        context.Time += deltaTime;
        context.DeltaTime = deltaTime;
        foreach (Unit unit in context.Units)
        {
            unit.ActStrategy.Act(unit, context);
        }

        context.Units.RemoveAll(unit => unit.Health <= 0);
    }
}

public class Context(List<Unit> units)
{
    public float Time;
    public float DeltaTime;
    public readonly List<Unit> Units = units;
}

public interface IActStrategy
{
    void Act(Unit self, Context context);
}

public enum Alignment
{
    Good,
    Evil
}

public class Unit(int health, Alignment alignment, Vector2 position, float moveSpeed, IActStrategy actStrategy)
{
    public int Health { get; private set; } = health;
    public Alignment Alignment { get; init; } = alignment;
    public Vector2 Position { get; private set; } = position;
    public float MoveSpeed { get; init; } = moveSpeed;
    public IActStrategy ActStrategy { get; init; } = actStrategy;

    public void ChangePosition(Vector2 delta)
    {
        Position += delta;
    }

    public void ChangeHealth(int delta)
    {
        Health += delta;
    }
}

public class Sword(float timeBetweenAttacks, float damage, float range)
{
    public float TimeBetweenAttacks { get; } = timeBetweenAttacks;
    public float Damage { get; } = damage;
    public float Range { get; } = range;
}

public class MeleeCombat(Sword sword) : IActStrategy
{
    public Sword Sword { get; } = sword;
    public float TimeOfLastAttack { get; private set; } = 0;

    public void Act(Unit self, Context context)
    {
        List<Unit> enemies = context.Units.Where(u => u.Alignment != self.Alignment).ToList();
        Unit closest = self.Closest(enemies);
        if (closest == null)
        {
            return;
        }

        self.Move(closest.Position, context.DeltaTime);

        if (CanAttack(self, closest, context))
        {
            closest.ChangeHealth(-(int)Sword.Damage);
            TimeOfLastAttack = context.Time;
        }
    }

    private bool CanAttack(Unit self, Unit target, Context context)
    {
        return self.DistanceTo(target).magnitude <= Sword.Range &&
               TimeOfLastAttack + Sword.TimeBetweenAttacks <= context.Time;
    }
}

public static class Util
{
    extension(Unit unit)
    {
        [CanBeNull]
        public Unit Closest(List<Unit> units)
        {
            return units.MinBy(u => Vector2.SqrMagnitude(unit.Position - u.Position));
        }

        public Vector2 DistanceTo(Unit other)
        {
            return other.Position - unit.Position;
        }

        public void Move(Vector2 target, float deltaTime)
        {
            Vector2 delta = target - unit.Position;
            const float threshold = 1f;
            if (delta.magnitude < threshold)
            {
                return;
            }

            Vector2 toMove = delta.normalized * unit.MoveSpeed * deltaTime;
            unit.ChangePosition(toMove);
        }
    }

    extension(Vector2 vector2)
    {
        public Vector2 Min(Vector2 other) => vector2.sqrMagnitude <= other.sqrMagnitude ? vector2 : other;
        public Vector2 Max(Vector2 other) => vector2.sqrMagnitude > other.sqrMagnitude ? vector2 : other;
    }
}