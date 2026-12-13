using ElevatorControl.Scheduling;

namespace ElevatorControl;

public sealed class Building
{
    private readonly IElevatorScheduler _scheduler;
    private readonly HashSet<HallCall> _outstandingCalls = [];

    public Building(int floorCount, IReadOnlyList<Elevator> elevators, IElevatorScheduler scheduler)
    {
        ArgumentNullException.ThrowIfNull(elevators);

        if (floorCount < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(floorCount), "A building needs at least two floors.");
        }

        if (elevators.Count == 0)
        {
            throw new ArgumentException("A building needs at least one elevator.", nameof(elevators));
        }

        if (elevators.Select(elevator => elevator.Id).Distinct(StringComparer.Ordinal).Count() != elevators.Count)
        {
            throw new ArgumentException("Elevator ids must be unique.", nameof(elevators));
        }

        if (elevators.Any(elevator => elevator.FloorCount != floorCount))
        {
            throw new ArgumentException("Every elevator must know the building's floor count.", nameof(elevators));
        }

        FloorCount = floorCount;
        Elevators = elevators.ToArray();
        _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
    }

    public int FloorCount { get; }

    public IReadOnlyList<Elevator> Elevators { get; }

    public IReadOnlyCollection<HallCall> OutstandingCalls => _outstandingCalls;

    public int TickCount { get; private set; }

    public bool IsIdle => _outstandingCalls.Count == 0 && Elevators.All(elevator => elevator.Stops.Count == 0);

    public Elevator? RequestHallCall(int floor, Direction direction)
    {
        if (floor < 1 || floor > FloorCount)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "The call is outside the building.");
        }

        if (direction is not (Direction.Up or Direction.Down))
        {
            throw new ArgumentException("A hall call needs a direction.", nameof(direction));
        }

        var call = new HallCall(floor, direction);
        if (!_outstandingCalls.Add(call))
        {
            return null;
        }

        var elevator = _scheduler.SelectElevator(call, Elevators);
        elevator.RequestStop(floor);
        return elevator;
    }

    public void SelectFloor(string elevatorId, int floor)
    {
        if (floor < 1 || floor > FloorCount)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "The destination is outside the building.");
        }

        var elevator = Elevators.SingleOrDefault(candidate => candidate.Id == elevatorId)
            ?? throw new ArgumentException($"Unknown elevator '{elevatorId}'.", nameof(elevatorId));

        elevator.RequestStop(floor);
    }

    public void Tick()
    {
        TickCount++;

        foreach (var elevator in Elevators)
        {
            var arrivedAt = elevator.Step();
            if (arrivedAt is int floor)
            {
                _outstandingCalls.RemoveWhere(call => call.Floor == floor);
            }
        }
    }

    public void Advance(int ticks)
    {
        if (ticks < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticks), "Ticks cannot be negative.");
        }

        for (var i = 0; i < ticks; i++)
        {
            Tick();
        }
    }
}
