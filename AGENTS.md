# AGENTS.md — Elevator Control System

Project instructions for AI coding agents working in this repository.

## Project

A small, deterministic domain model of an office building with several floors and more than one elevator. It is a completed take-home exercise: the interesting part is the design and the tests, not a finished product.

- Language: C# / .NET 10
- Tests: xUnit, 13 tests
- One command: `dotnet test`
- No UI, persistence, networking or application configuration by design.

## Commands

```powershell
dotnet test
dotnet test --filter FullyQualifiedName~SchedulerTests
dotnet test --filter FullyQualifiedName~TravelPolicyTests
dotnet build -warnaserror
dotnet format --verify-no-changes
```

Expected: `Passed!` with 13 tests. On .NET 11 SDKs a harmless `VSTEST_ARTIFACTS_DIRECTORY` warning may appear; the `Passed!` line is the result.

## Structure

- `src/ElevatorControl/Building.cs` — aggregate root: `RequestHallCall`, `SelectFloor`, `Tick`, `Advance`, `IsIdle`.
- `src/ElevatorControl/Elevator.cs` — `CurrentFloor`, `Direction`, `Stops`, `VisitedFloors`, `RequestStop`, `Step`, `ArriveAt`.
- `src/ElevatorControl/Scheduling/IElevatorScheduler.cs` — `NearestElevatorScheduler`, `DirectionAwareScheduler`.
- `src/ElevatorControl/Travel/ITravelPolicy.cs` — `NearestStopPolicy`, `ScanTravelPolicy`.
- `src/ElevatorControl/Direction.cs`, `HallCall.cs` — direction enum and call record.
- `tests/ElevatorControl.Tests/` — 13 tests in `BasicElevatorTests`, `SchedulerTests`, `TravelPolicyTests`, `EdgeCaseTests`; `Scenario.cs` is a test helper.

## Design rules (do not break)

- Keep the design minimal. **Do not add** an event bus, a clock abstraction, a DI container or a generic command layer.
- Keep the two seams:
  - `IElevatorScheduler` — who answers a hall call (`NearestElevatorScheduler`, `DirectionAwareScheduler`).
  - `ITravelPolicy` — where a car goes next (`NearestStopPolicy`, `ScanTravelPolicy`).
- New rules (out-of-service, rush hour, badge, capacity, zoning) must be a local change at one of those seams plus a test.
- `Tick()` is deterministic: one tick moves one floor; a stop is served if the car lands on it or is already there; after the last stop `Direction` resets to `Idle`.
- Duplicate calls are idempotent: `HallCall` is a record used in a `HashSet`; `Elevator.Stops` is a `SortedSet<int>`.
- A stop serves all outstanding calls on that floor. This is a deliberate simplification; do not "fix" it without being asked.
- No UI, persistence, networking or application configuration files.
- After code changes, run `dotnet test`. Do not commit, push or rewrite git history unless explicitly asked.
- Do not add local tool files or secrets.

## Working with the author

- This repository is the author's take-home solution. Help explain, review or extend it; do not rewrite it unless asked.
- Match the author's language (Polish or English). Keep answers short: 2–5 sentences, at most 3 bullets.
- When asked about the design: assumptions → model → the two seams → tests → trade-offs.
- When asked for a change: state the shape first (file + test), then the smallest diff, then run `dotnet test`.
- When asked how AI was used: say what the agent wrote and what the author designed or rewrote; do not claim "AI wrote it". The process is documented in `README.md` and `PROMPTS.md`.
- If something is unknown, say so plainly and give the smallest next verification step.
