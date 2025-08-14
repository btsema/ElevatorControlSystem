using System.Collections.Generic;
using ElevatorSim.Domain;

namespace ElevatorSim.Tests.Fakes
{
    public sealed class FakeRandom : IRandom
    {
        private readonly Queue<double> _d = new();
        private readonly Queue<int> _i = new();
        public void EnqueueDouble(params double[] xs){ foreach(var x in xs) _d.Enqueue(x); }
        public void EnqueueInt(params int[] xs){ foreach(var x in xs) _i.Enqueue(x); }
        public double NextDouble()=> _d.Count>0? _d.Dequeue():0.0;
        public int Next(int min, int max)=> _i.Count>0? _i.Dequeue():min;
    }
}
