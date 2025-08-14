namespace ElevatorSim.Domain
{
    public sealed record CarCall(int DestinationFloor)
    {
        public override string ToString() => $"CarCall(to F{DestinationFloor})";
    }
}
