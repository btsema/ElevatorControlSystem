using ElevatorSim.Domain;
using ElevatorSim.Infrastructure;
using ElevatorSim.Tests.Fakes;
using Xunit;
using System.Collections.Generic;

namespace ElevatorSim.Tests
{
    public class DispatchStrategySpecs
    {
        [Fact]
        public void Strategy_prefers_idle_nearest_then_eta()
        {
            var floors = new Floors(1,10);
            var clock = new SimulationClock();
            var log = new FakeLogger();
            var s = new DirectionalNearestStrategy();

            var e1 = new Elevator(1, 1, floors, clock, log);
            var e2 = new Elevator(2, 8, floors, clock, log);
            var elevators = new List<Elevator>{ e1, e2 };

            var call = new HallCall(7, Direction.Down);
            var idx = s.ChooseElevatorFor(call, elevators);
            Assert.Equal(1, idx);
        }
    }
}
