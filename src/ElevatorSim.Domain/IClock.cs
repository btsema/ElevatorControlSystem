namespace ElevatorSim.Domain
{
    public interface IClock
    {
        long NowSeconds { get; }
        void AdvanceSeconds(int seconds);
    }
}
