using System;
using System.Collections.Generic;
using System.Linq;

namespace ElevatorSim.Domain
{
    public sealed class Elevator
    {
        public int Id { get; }
        public int CurrentFloor { get; private set; }
        public Direction Direction { get; private set; } = Direction.Idle;
        public ElevatorMotionState MotionState { get; private set; } = ElevatorMotionState.Idle;
        public long StateEnteredAt { get; private set; }

        private readonly SortedSet<int> _upStops = new();
        private readonly SortedSet<int> _downStops = new(Comparer<int>.Create((a,b) => b.CompareTo(a))); // high->low

        public const int SecondsPerFloor = 10;
        public const int DoorDwellSeconds = 10;

        private readonly Floors _floors;
        private readonly IClock _clock;
        private readonly ILogger _log;

        public Elevator(int id, int startFloor, Floors floors, IClock clock, ILogger log)
        {
            Id = id;
            CurrentFloor = startFloor;
            _floors = floors;
            _clock = clock;
            _log = log;
            StateEnteredAt = clock.NowSeconds;
        }

        public IReadOnlyCollection<int> UpStops => _upStops;
        public IReadOnlyCollection<int> DownStops => _downStops;
        public bool HasWork => _upStops.Count > 0 || _downStops.Count > 0;

        public void AssignHallCall(HallCall call)
        {
            if (!_floors.IsValid(call.Floor)) throw new ArgumentOutOfRangeException(nameof(call.Floor));
            AddStop(call.Floor);
            _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: assigned {call}");
        }

        public void AddCarCall(CarCall call)
        {
            if (!_floors.IsValid(call.DestinationFloor)) throw new ArgumentOutOfRangeException(nameof(call.DestinationFloor));
            AddStop(call.DestinationFloor);
            _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: got {call}");
        }

        private void AddStop(int floor)
        {
            if (floor == CurrentFloor && MotionState == ElevatorMotionState.DoorOpen)
                return;

            if (floor > CurrentFloor) _upStops.Add(floor);
            else if (floor < CurrentFloor) _downStops.Add(floor);
            else
            {
                if (Direction != Direction.Down) _upStops.Add(floor); else _downStops.Add(floor);
            }
        }

        public void Tick()
        {
            switch (MotionState)
            {
                case ElevatorMotionState.Idle:
                    DecideNextActionFromIdle();
                    break;
                case ElevatorMotionState.Moving:
                    HandleMoving();
                    break;
                case ElevatorMotionState.DoorOpen:
                    HandleDoorOpen();
                    break;
            }
        }

        private void DecideNextActionFromIdle()
        {
            if (!HasWork)
            {
                Direction = Direction.Idle;
                return;
            }

            if (_upStops.Count > 0)
            {
                Direction = Direction.Up;
                Transition(ElevatorMotionState.Moving);
            }
            else if (_downStops.Count > 0)
            {
                Direction = Direction.Down;
                Transition(ElevatorMotionState.Moving);
            }
        }

        private void HandleMoving()
        {
            var elapsed = _clock.NowSeconds - StateEnteredAt;
            if (elapsed < SecondsPerFloor) return;

            CurrentFloor += (int)Direction;
            StateEnteredAt = _clock.NowSeconds;
            _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: arrived F{CurrentFloor}");

            bool shouldStop = (Direction == Direction.Up && _upStops.Contains(CurrentFloor)) ||
                              (Direction == Direction.Down && _downStops.Contains(CurrentFloor));

            if (shouldStop)
            {
                _upStops.Remove(CurrentFloor);
                _downStops.Remove(CurrentFloor);
                Transition(ElevatorMotionState.DoorOpen);
                return;
            }

            bool hasAhead = Direction == Direction.Up ? _upStops.Any(s => s > CurrentFloor) : _downStops.Any(s => s < CurrentFloor);
            bool hasBehind = Direction == Direction.Up ? _downStops.Count > 0 : _upStops.Count > 0;

            if (!hasAhead && hasBehind)
            {
                if ((Direction == Direction.Up && _downStops.Contains(CurrentFloor)) || (Direction == Direction.Down && _upStops.Contains(CurrentFloor)))
                {
                    _upStops.Remove(CurrentFloor);
                    _downStops.Remove(CurrentFloor);
                    Transition(ElevatorMotionState.DoorOpen);
                }
                else
                {
                    Direction = Direction == Direction.Up ? Direction.Down : Direction.Up;
                    _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: reversing to {Direction}");
                }
            }
        }

        private void HandleDoorOpen()
        {
            var elapsed = _clock.NowSeconds - StateEnteredAt;
            if (elapsed == 0)
            {
                _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: doors open at F{CurrentFloor}, boarding/alighting...");
            }

            if (elapsed < DoorDwellSeconds) return;

            if (_upStops.Count == 0 && _downStops.Count == 0)
            {
                Direction = Direction.Idle;
                Transition(ElevatorMotionState.Idle);
            }
            else
            {
                bool hasAhead = Direction == Direction.Up ? _upStops.Any(s => s > CurrentFloor) : _downStops.Any(s => s < CurrentFloor);
                if (!hasAhead)
                {
                    Direction = Direction == Direction.Up ? Direction.Down : Direction.Up;
                }
                Transition(ElevatorMotionState.Moving);
            }
        }

        private void Transition(ElevatorMotionState newState)
        {
            MotionState = newState;
            StateEnteredAt = _clock.NowSeconds;
            switch (newState)
            {
                case ElevatorMotionState.Idle:
                    _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: idle at F{CurrentFloor}");
                    break;
                case ElevatorMotionState.Moving:
                    _log.Info($"t={_clock.NowSeconds,4}s | Car {Id}: moving {Direction} from F{CurrentFloor}");
                    break;
                case ElevatorMotionState.DoorOpen:
                    break;
            }
        }

        public override string ToString() => $"Car {Id}: F{CurrentFloor} [{Direction}] {MotionState} (↑:{string.Join(',', _upStops)} ↓:{string.Join(',', _downStops)})";
    }
}
