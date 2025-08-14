namespace ElevatorSim.Domain
{
    public sealed record Floors(int Min = 1, int Max = 10)
    {
        public bool IsValid(int floor) => floor >= Min && floor <= Max;
    }
}
