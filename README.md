## Projects

- `ElevatorSim.Domain` — Pure domain: elevators, dispatcher, building controller, abstractions.
- `ElevatorSim.Infrastructure` — Console logger, simulation clock, RNG, call generator.
- `ElevatorSim.ConsoleApp` — Wires everything and runs a per-second simulation loop.
- `ElevatorSim.Tests` — xUnit tests for timing, direction behavior, dispatch, and building flow.

## Build & Run

```bash
# From the repo root (folder containing src/ and tests/)
dotnet build
dotnet test

# Run the console app
dotnet run --project src/ElevatorSim.ConsoleApp/ElevatorSim.ConsoleApp.csproj
```
