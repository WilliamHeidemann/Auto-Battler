using Simulation.Models;
using UnityEngine;

namespace Simulation.Abilities;

public class Heal(Cast cast) : IAbility
{
    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new HealReady(target);

        if (!self.InRange(target, cast.Range)) return false;
        cast.IsCasting = true;
        return cast.IsReady;
    }

    public void Update(float deltaTime)
    {
        if (cast.IsCasting)
        {
            cast.Progress(deltaTime);
        }
    }
}

public class HealReady(Unit target) : IReadyAbility
{
    private const int AmountToHeal = 40;
    public void Activate()
    {
        target.ChangeHealth(AmountToHeal);
    }
}