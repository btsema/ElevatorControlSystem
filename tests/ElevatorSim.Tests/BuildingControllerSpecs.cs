using ElevatorSim.Domain;
using ElevatorSim.Infrastructure;
using ElevatorSim.Tests.Fakes;
using Xunit;
using System.Linq;

namespace ElevatorSim.Tests
{
    public class BuildingControllerSpecs
    {
        [Fact]
        public void Building_assigns_and_elevator_services_call()
        {
            var floors = new Floors(1,10);
            var clock = new SimulationClock();
            var log = new FakeLogger();
            var building = new BuildingController(4, floors, clock, log, new DirectionalNearestStrategy());

            building.EnqueueHallCall(new HallCall(4, Direction.Up));
            for(int t=0;t<200;t++){ building.Tick(); clock.AdvanceSeconds(1);} // ~200s

            Assert.Contains(building.Elevators, e => e.CurrentFloor == 4 && e.MotionState != ElevatorMotionState.Moving);
        }
    }
}
