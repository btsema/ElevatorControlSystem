using System.Collections.Generic;

namespace ElevatorSim.Domain
{
    public interface IDispatchStrategy
    {
        int ChooseElevatorFor(HallCall call, IReadOnlyList<Elevator> elevators);
    }
}
