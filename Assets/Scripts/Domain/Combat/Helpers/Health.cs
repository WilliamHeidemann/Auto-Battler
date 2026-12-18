using System;

namespace Domain.Combat.Helpers;

public class Health(Func<int> maxHealthProvider)
{
    public int MaxHealth => maxHealthProvider();
    public int Remaining { get; private set; } = maxHealthProvider();
    public float Ratio => Remaining / (float)MaxHealth;
    public bool IsDead => Remaining <= 0;
    public bool IsAlive => Remaining > 0;
    public bool HasFullHealth => Remaining >= MaxHealth;

    public void ChangeHealth(int delta)
    {
        Remaining = Math.Min(MaxHealth, Math.Max(0, Remaining + delta));
    }
}