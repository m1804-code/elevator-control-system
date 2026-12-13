# Prompt log

I kept the agent on a short leash: design first, one seam at a time, tests close behind each behaviour, then a review pass. The repository is deliberately small; the interesting part is the two decisions that can be swapped.

## Recreate from scratch

If I had to rebuild it, I would start with this prompt:

> You are helping me with a take-home exercise: an elevator control system for an office building. Use C#/.NET 10 and xUnit. The building has several floors and more than one elevator. People press a hall button (floor + direction) and, once inside, select a destination floor. The system decides which elevator answers each hall call and moves the cars. Time must be deterministic: a `Tick()` or `Step()` method, no threads, timers or waiting. Two decisions must be replaceable without a rewrite: how an elevator is chosen for a call, and how an elevator chooses its next stop. Keep the model small: `Building`, `Elevator`, `HallCall`, one scheduler interface, one travel-policy interface. Do not add an event bus, a clock abstraction, a command layer, persistence, a UI or a DI container. Start by proposing the model and the tick semantics; do not write code until I approve.

## The sequence I actually used

### 1. Design brief

> Propose the smallest object model that satisfies the exercise. Name the aggregate, the entities, the two seams and the tick semantics. List the assumptions you would put in the README. No code.

The first proposal had `ElevatorSystem`, `DispatchStrategy`, `MovementStrategy`, a `SimulationClock` and an event bus. I kept `Building`, `Elevator`, `IElevatorScheduler` and `ITravelPolicy`; the rest was indirection without a requirement.

### 2. Domain and tick

> Implement the model with `Building`, `Elevator`, `HallCall`, `Direction`. A tick moves one floor or serves a stop. The elevator stores pending stops and visited floors. Add validation for floors and elevator ids. Keep door behaviour out of scope: arrival is instantaneous.

The first version had a `DoorsOpen` state and a door timer. I removed it: the exercise asks for position, direction and stops, not a door simulation.

### 3. Who answers the call

> Add `IElevatorScheduler` with `NearestElevatorScheduler`. It picks the closest car, prefers an idle car on a tie and breaks remaining ties by id. Add a test with two cars where the nearest one is chosen.

### 4. Tests as a story

> Write tests that read like a story of the building: a single car serving one call, several calls served in travel order, and one edge case. Use comments to explain the scenario. Assert floors and the order of visited stops, not internal counters.

The first tests asserted exact tick counts everywhere. I loosened most of them to behaviour: where the car is, which floors it visited, and whether the call is still outstanding. The one exception is the three-tick trip in the first test, where the tick count is the story.

### 5. Where the car goes next

> Extract the stop-order decision into `ITravelPolicy`. Add `NearestStopPolicy` and `ScanTravelPolicy` (LOOK/SCAN: finish the current direction, then reverse). Keep the elevator independent of the policy implementation.

### 6. A second scheduler

> Add `DirectionAwareScheduler`. It should prefer a car that is idle or already moving towards the call in the same direction, and penalise a car moving away or in the opposite direction. Add a test that runs the same building with both schedulers and asserts different assignments.

The first cost function treated a moving car as if it could reverse instantly, so it kept choosing the geometrically closest car. I replaced it with an explicit "same direction and call ahead" check.

### 7. Edge cases

> Add the edge cases that matter: a call on the current floor (serve without moving) and a duplicate call (one stop, one outstanding call). Explain why each one matters in a comment.

### 8. Review and simplify

> Review the repository for over-engineering. Remove any abstraction that does not serve the exercise. Check that every public type has a reason to exist, that the tests read like behaviour, and that the README states the assumptions and the trade-offs. Do not add features for the interview extensions; describe them in "what next".

The review found a real state bug: after the last stop, `Direction` stayed `Up`/`Down`, so an empty car could be scored as if it were still travelling. I reset it in `ArriveAt` and added `An_empty_car_is_idle_for_the_next_call`. It also suggested removing the unassigned-call queue, because the built-in schedulers always return a car; I did, which made the contract simpler.

### 9. README and process

> Write a short README: how to run the tests, assumptions, scheduling strategy and why, what you would do next, and a "How I worked" section covering the AI collaboration. Do not invent metrics or a day-by-day diary.

## What I rejected

- An event bus between the building and the elevators: no requirement, harder to follow.
- A `SimulationClock`: `Tick()` already is the clock.
- A generic `ICommand`/`IHandler` layer: two operations do not need a bus.
- A door state machine: the exercise does not ask for it, and it doubles the tick cases.
- A DI container: constructor injection is enough for two seams.
- Tests that assert every intermediate tick: behaviour is the contract, not the stopwatch.

## What I wrote or rewrote by hand

- The two interfaces and their responsibility split.
- The SCAN policy and its reversal rule.
- The direction-aware cost function and the comparison test.
- The assumptions and the "what next" list.
- The final pass over every test name and comment.
