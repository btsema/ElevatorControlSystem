using System.Collections.Generic;
using ElevatorSim.Domain;

namespace ElevatorSim.Infrastructure
{
    public sealed class CallGenerator
    {
        private readonly Floors _floors;
        private readonly IRandom _rng;
        private readonly double _callsPerMinute;
        private readonly ILogger _log;

        public CallGenerator(Floors floors, IRandom rng, double callsPerMinute, ILogger log)
        {
            _floors = floors; _rng = rng; _callsPerMinute = callsPerMinute; _log = log;
        }

        public IEnumerable<HallCall> GeneratePerSecond()
        {
            double p = _callsPerMinute / 60.0;
            if (_rng.NextDouble() < p)
            {
                int floor = _rng.Next(_floors.Min, _floors.Max + 1);
                Direction dir = floor == _floors.Min ? Direction.Up : floor == _floors.Max ? Direction.Down : (_rng.NextDouble() < 0.5 ? Direction.Up : Direction.Down);
                yield return new HallCall(floor, dir);
            }
        }
    }
}
