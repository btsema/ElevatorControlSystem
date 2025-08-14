using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace ElevatorSim.Domain
{
    public sealed class BuildingController
    {
        private readonly Floors _floors;
        private readonly IClock _clock;
        private readonly ILogger _log;
        private readonly IDispatchStrategy _strategy;
        private readonly List<Elevator> _elevators;
        private readonly ConcurrentQueue<HallCall> _pendingCalls = new();

        public BuildingController(int elevatorCount, Floors floors, IClock clock, ILogger log, IDispatchStrategy strategy)
        {
            if (elevatorCount <= 0) throw new System.ArgumentOutOfRangeException(nameof(elevatorCount));
            _floors = floors;
            _clock = clock;
            _log = log;
            _strategy = strategy;
            _elevators = Enumerable.Range(1, elevatorCount)
                .Select(i => new Elevator(i, startFloor: 1, floors, clock, log))
                .ToList();
        }

        public IReadOnlyList<Elevator> Elevators => _elevators;

        public void EnqueueHallCall(HallCall call)
        {
            _log.Info($"t={_clock.NowSeconds,4}s | Request: {call}");
            _pendingCalls.Enqueue(call);
        }

        public void Tick()
        {
            while (_pendingCalls.TryDequeue(out var call))
            {
                var idx = _strategy.ChooseElevatorFor(call, _elevators);
                _elevators[idx].AssignHallCall(call);
            }

            foreach (var e in _elevators)
            {
                e.Tick();
            }
        }

        public void LogSnapshot()
        {
            foreach (var e in _elevators)
                _log.Info($"   {e}");
        }
    }
}
