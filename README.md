# Elevator Control System

A small, deterministic domain model of an office building with several floors and more than one elevator. This is a take-home exercise: the goal is design thinking and verification, not a finished product.

## Run

Requires the .NET 10 SDK or newer.

```bash
dotnet test
```

On .NET 11 SDKs the test host may print a `VSTEST_ARTIFACTS_DIRECTORY` warning; it is a host message, not a failure. The `Passed!` line is the result.

The tests use xUnit. There is no UI, persistence, networking or configuration by design.

## Design

```text
Building
  |-- IElevatorScheduler   decides which car answers a hall call
  |-- Elevator[]           knows its floor, direction and pending stops
  |     `-- ITravelPolicy  decides which stop comes next
  `-- Tick()               advances the simulation by one step
```

- `Elevator` knows where it is, which direction it is travelling and which floors it still needs to stop at.
- `Building` receives hall calls and car calls, asks the scheduler for a car and advances time.
- `IElevatorScheduler` is the "who answers this call?" seam.
- `ITravelPolicy` is the "where does this car go next?" seam.
- `Building.Tick()` is deterministic: one tick moves a car by one floor; if it reaches a stop, or is already on one, it serves that stop in the same tick. No threads, timers or waiting.

C# is my strongest language; the design maps directly to Java/Spring or TypeScript. There is no React UI here because the brief explicitly asks to leave it out.

## Assumptions

1. Floors are numbered 1..N; there is one building and no basements.
2. A hall call is a floor plus a direction (`Up`/`Down`). Duplicate calls are idempotent.
3. A car call is just a destination floor selected inside the car.
4. One tick = one floor of travel. Arrival is instantaneous: there is no door dwell, passenger transfer time, acceleration or capacity limit.
5. A stop serves all outstanding calls on that floor. A real system would keep separate up/down queues and a door state; this is a deliberate simplification. Another car may still have that floor as a stop and will visit it even though the call is already cleared.
6. Every elevator has the same speed and serves every floor.
7. The simulation is single-threaded. A production adapter would drive `Tick()` from a clock and serialise commands per building.
8. Out-of-service cars, zoning, badge-restricted floors and destination dispatch are extension points, not core features.

## Scheduling strategy

Two decisions are deliberately separate.

**Who gets the call**

- `NearestElevatorScheduler` picks the closest car.
- `DirectionAwareScheduler` penalises a car that is moving away or in the opposite direction; a car already moving in the same direction with the call ahead wins.
- The tests use direction-aware as their default setup.

**Where the car goes next**

- `NearestStopPolicy` always takes the closest stop.
- `ScanTravelPolicy` finishes the current direction first and only reverses when there is nothing left ahead (LOOK/SCAN).
- The tests use SCAN as their default setup, because it avoids reversing in the middle of a trip.

Both are small, pure strategies. `The_same_building_can_run_with_two_different_schedulers` and `The_same_building_can_run_with_two_different_travel_policies` run identical buildings with different rules and assert different behaviour. Swapping a rule is a constructor change, not a rewrite.

## Edge cases

- A call on the floor where the car already stands is served without moving; a round trip would be wasteful.
- Duplicate calls are served once; two people pressing the same button do not create two stops.

## What I would do next

- Add capacity and a full-car signal, so a full car can skip hall calls.
- Add out-of-service handling with reassignment of calls and a safe evacuation stop.
- Add rush-hour dispatch from the lobby and badge/access rules at the scheduler boundary.
- Replace the heuristic ETA with a small simulation of each candidate's route, add wait-time metrics, and add property-based invariants: no stop skipped, no call lost, no floor jumped, eventual idle.

## How I worked

I started with a one-page design before prompting: the `Building` aggregate, the `Elevator` state, and the two seams above. I sketched the interfaces and the key scenarios before implementation, then built the model and the tests together.

I used OpenCode with DeepSeek V4.1 as the main coding agent. The initial design pass suggested an event bus, a clock abstraction and a generic command layer; I rejected all three because they added indirection without a requirement. The first direction-aware cost function also treated a moving car as if it could reverse instantly; I replaced it with the "same direction and ahead" check and added the two-scheduler comparison test. The final review caught a stale direction after the last stop: an empty car still looked as if it were travelling. I reset the direction on arrival and added a regression test.

I wrote the scheduler and travel-policy interfaces, the SCAN policy and the final cost function by hand. The agent wrote most of the boilerplate, test scaffolding and README drafts; I reviewed every line and rewrote anything I could not explain. The prompt log is in [`PROMPTS.md`](PROMPTS.md).
