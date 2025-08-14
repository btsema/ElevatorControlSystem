using ElevatorSim.Domain;
using ElevatorSim.Infrastructure;
using ElevatorSim.Tests.Fakes;
using Xunit;

namespace ElevatorSim.Tests
{
    public class ElevatorTimingSpecs
    {
        [Fact]
        public void Moves_one_floor_every_10s_and_opens_doors_for_10s()
        {
            var floors = new Floors(1,10);
            var clock = new SimulationClock();
            var log = new FakeLogger();
            var e = new Elevator(id:1, startFloor:1, floors, clock, log);

            e.AssignHallCall(new HallCall(3, Direction.Up));

            e.Tick();
            Assert.Equal(ElevatorMotionState.Moving, e.MotionState);

            clock.AdvanceSeconds(10); e.Tick();
            Assert.Equal(2, e.CurrentFloor);

            clock.AdvanceSeconds(10); e.Tick();
            Assert.Equal(3, e.CurrentFloor);
            Assert.Equal(ElevatorMotionState.DoorOpen, e.MotionState);

            clock.AdvanceSeconds(9); e.Tick(); Assert.Equal(ElevatorMotionState.DoorOpen, e.MotionState);
            clock.AdvanceSeconds(1); e.Tick();
            Assert.Equal(ElevatorMotionState.Idle, e.MotionState);
        }

        [Fact]
        public void Continues_in_direction_until_no_more_stops_then_reverses()
        {
            var floors = new Floors(1,10);
            var clock = new SimulationClock();
            var log = new FakeLogger();
            var e = new Elevator(1, 5, floors, clock, log);

            e.AssignHallCall(new HallCall(8, Direction.Up));
            e.AddCarCall(new CarCall(9));
            e.AssignHallCall(new HallCall(3, Direction.Down));

            while (!(e.CurrentFloor==8 && e.MotionState==ElevatorMotionState.DoorOpen)) { clock.AdvanceSeconds(1); e.Tick(); }
            for(int i=0;i<40;i++){ clock.AdvanceSeconds(1); e.Tick(); }
            Assert.True(e.CurrentFloor >= 9);
            Assert.Equal(Direction.Down, e.Direction);
        }
    }
}
