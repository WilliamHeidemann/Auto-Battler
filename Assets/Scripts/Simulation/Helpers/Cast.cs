using Simulation.Models;

namespace Simulation.Abilities;

public class Cast(float castTime) : Cooldown(castTime)
{
    public bool IsCasting { get; set; }
    
    public override void Update(float deltaTime)
    {
        if (IsCasting)
        {
            base.Update(deltaTime);
        }
    }
}