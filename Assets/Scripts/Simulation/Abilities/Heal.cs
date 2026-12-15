using Simulation.Models;

namespace Simulation.Abilities;

public class Heal(Cast cast) : ICastAbility
{
    public Cast Cast { get; } = cast;
    public float Range { get; } = 5f;
    
    public bool IsReady(Unit self, Unit target, out IReadyAbility ability)
    {
        ability = new HealReady(target);

        if (!self.InRange(target, Range))
        {
            return false;
        }

        Cast.IsCasting = true;

        return Cast.IsReady;
    }

    public void Update(float deltaTime)
    {
        if (Cast.IsCasting)
        {
            Cast.Update(deltaTime);
        }
    }

    public void Reset() => Cast.Reset();

    private class HealReady(Unit target) : IReadyAbility
    {
        private const int AmountToHeal = 40;

        public void Activate()
        {
            target.ChangeHealth(AmountToHeal);
        }
    }
}

