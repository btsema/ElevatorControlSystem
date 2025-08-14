using System;
using System.Collections.Generic;
using System.Linq;

namespace ElevatorSim.Domain
{
    // Naive but practical: prefer cars already moving toward the call and passing that floor; else nearest idle; else minimal ETA.
    public sealed class DirectionalNearestStrategy : IDispatchStrategy
    {
        public int ChooseElevatorFor(HallCall call, IReadOnlyList<Elevator> elevators)
        {
            var candidates = elevators
                .Select((e, idx) => new { idx, e })
                .ToList();

            var passing = candidates
                .Where(c => c.e.Direction == call.Direction &&
                            ((call.Direction == Direction.Up && c.e.CurrentFloor <= call.Floor && c.e.UpStops.Any(s => s >= call.Floor)) ||
                             (call.Direction == Direction.Down && c.e.CurrentFloor >= call.Floor && c.e.DownStops.Any(s => s <= call.Floor))))
                .OrderBy(c => Math.Abs(c.e.CurrentFloor - call.Floor))
                .FirstOrDefault();
            if (passing != null) return passing.idx;

            var idle = candidates
                .Where(c => c.e.Direction == Direction.Idle && !c.e.HasWork)
                .OrderBy(c => Math.Abs(c.e.CurrentFloor - call.Floor))
                .FirstOrDefault();
            if (idle != null) return idle.idx;

            var best = candidates
                .OrderBy(c => EtaSeconds(c.e, call))
                .First();
            return best.idx;
        }

        private static int EtaSeconds(Elevator e, HallCall call)
        {
            int floors = Math.Abs(e.CurrentFloor - call.Floor);
            int move = floors * Elevator.SecondsPerFloor;
            int penalty = 0;
            if (e.Direction != Direction.Idle && ((e.Direction == Direction.Up && call.Floor < e.CurrentFloor) || (e.Direction == Direction.Down && call.Floor > e.CurrentFloor)))
                penalty += Elevator.DoorDwellSeconds;
            return move + penalty;
        }
    }
}
