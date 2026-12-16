using System;

namespace Domain.Combat.Helpers;

public class Health(int maxHealth)
{
    public int MaxHealth { get; } = maxHealth;
    public int Remaining { get; private set; } = maxHealth;
    public float Ratio => Remaining / (float)MaxHealth;
    public bool IsDead => Remaining <= 0;
    public bool IsAlive => Remaining > 0;
    public bool HasFullHealth => Remaining >= MaxHealth;

    public void ChangeHealth(int delta)
    {
        Remaining = Math.Min(MaxHealth, Math.Max(0, Remaining + delta));
    }
}