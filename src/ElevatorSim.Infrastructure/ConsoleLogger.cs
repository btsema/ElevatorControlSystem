using System;
using ElevatorSim.Domain;

namespace ElevatorSim.Infrastructure
{
    public sealed class ConsoleLogger : ILogger
    {
        public void Info(string message) => Console.WriteLine(message);
    }
}
