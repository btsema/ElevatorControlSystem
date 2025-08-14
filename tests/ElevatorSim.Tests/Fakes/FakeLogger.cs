using System.Collections.Generic;
using ElevatorSim.Domain;

namespace ElevatorSim.Tests.Fakes
{
    public sealed class FakeLogger : ILogger
    {
        public readonly List<string> Lines = new();
        public void Info(string m) => Lines.Add(m);
    }
}
