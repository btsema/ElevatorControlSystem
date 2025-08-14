using System;
using System.Linq;
using System.Threading;
using ElevatorSim.Domain;
using ElevatorSim.Infrastructure;

namespace ElevatorSim.ConsoleApp
{
    public static class Program
    {
        private static bool _stop = false;

        public static void Main(string[] args)
        {
            var floors = new Floors(1, 10);
            var clock = new SimulationClock();
            var log = new ConsoleLogger();
            var strategy = new DirectionalNearestStrategy();
            var building = new BuildingController(elevatorCount: 4, floors, clock, log, strategy);
            var callGen = new CallGenerator(floors, new SystemRandom(), callsPerMinute: 6, log);

            log.Info("Starting Elevator Simulation (Ctrl+C to stop)\n");
            Console.CancelKeyPress += (s, e) => { e.Cancel = true; _stop = true; };

            while (!_stop)
            {
                foreach (var call in callGen.GeneratePerSecond())
                    building.EnqueueHallCall(call);

                building.Tick();

                foreach (var e in building.Elevators.Where(x => x.MotionState == ElevatorMotionState.DoorOpen))
                {
                    if (new SystemRandom().NextDouble() < 0.5)
                    {
                        int dest;
                        var rng = new SystemRandom();
                        do { dest = rng.Next(floors.Min, floors.Max + 1); } while (dest == e.CurrentFloor);
                        e.AddCarCall(new CarCall(dest));
                    }
                }

                if (clock.NowSeconds % 20 == 0)
                {
                    log.Info("Snapshot:");
                    building.LogSnapshot();
                }

                clock.AdvanceSeconds(1);
                Thread.Sleep(50);
            }

            log.Info("Simulation stopped.");
        }
    }
}
