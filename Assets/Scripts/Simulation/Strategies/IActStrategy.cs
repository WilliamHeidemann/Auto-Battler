using Simulation.Models;

namespace Simulation.Strategies;

public interface IActStrategy
{
    void Act(Unit self, Context context);
}