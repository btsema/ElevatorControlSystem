namespace ElevatorSim.Domain
{
    public sealed record HallCall(int Floor, Direction Direction)
    {
        public override string ToString() => $"HallCall(F{Floor}, {Direction})";
    }
}
