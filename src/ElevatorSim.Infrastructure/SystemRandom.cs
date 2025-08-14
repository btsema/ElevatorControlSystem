using System;
using ElevatorSim.Domain;

namespace ElevatorSim.Infrastructure
{
    public sealed class SystemRandom : IRandom
    {
        private readonly Random _rng = new();
        public int Next(int minInclusive, int maxExclusive) => _rng.Next(minInclusive, maxExclusive);
        public double NextDouble() => _rng.NextDouble();
    }
}
