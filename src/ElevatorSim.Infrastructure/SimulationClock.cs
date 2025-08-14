using ElevatorSim.Domain;

namespace ElevatorSim.Infrastructure
{
    public sealed class SimulationClock : IClock
    {
        public long NowSeconds { get; private set; }
        public void AdvanceSeconds(int seconds)
        {
            if (seconds < 0) throw new System.ArgumentOutOfRangeException(nameof(seconds));
            NowSeconds += seconds;
        }
    }
}
