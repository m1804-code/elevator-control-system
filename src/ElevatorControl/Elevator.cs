using ElevatorControl.Travel;

namespace ElevatorControl;

public sealed class Elevator
{
    private readonly ITravelPolicy _travelPolicy;
    private readonly SortedSet<int> _stops = [];
    private readonly List<int> _visitedFloors = [];

    public Elevator(string id, int currentFloor, int floorCount, ITravelPolicy travelPolicy)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Elevator id is required.", nameof(id));
        }

        if (floorCount < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(floorCount), "A building needs at least two floors.");
        }

        if (currentFloor < 1 || currentFloor > floorCount)
        {
            throw new ArgumentOutOfRangeException(nameof(currentFloor), "The starting floor is outside the building.");
        }

        Id = id;
        CurrentFloor = currentFloor;
        FloorCount = floorCount;
        _travelPolicy = travelPolicy ?? throw new ArgumentNullException(nameof(travelPolicy));
    }

    public string Id { get; }

    public int CurrentFloor { get; private set; }

    public int FloorCount { get; }

    public Direction Direction { get; private set; } = Direction.Idle;

    public IReadOnlyCollection<int> Stops => _stops;

    public IReadOnlyList<int> VisitedFloors => _visitedFloors;

    public void RequestStop(int floor)
    {
        if (floor < 1 || floor > FloorCount)
        {
            throw new ArgumentOutOfRangeException(nameof(floor), "The requested floor is outside the building.");
        }

        _stops.Add(floor);
    }

    public int? Step()
    {
        if (_stops.Count == 0)
        {
            Direction = Direction.Idle;
            return null;
        }

        var nextStop = _travelPolicy.SelectNextStop(CurrentFloor, Direction, _stops);
        if (nextStop is null)
        {
            Direction = Direction.Idle;
            return null;
        }

        if (nextStop == CurrentFloor)
        {
            return ArriveAt(CurrentFloor);
        }

        Direction = nextStop > CurrentFloor ? Direction.Up : Direction.Down;
        CurrentFloor += Direction == Direction.Up ? 1 : -1;

        return _stops.Contains(CurrentFloor) ? ArriveAt(CurrentFloor) : null;
    }

    private int ArriveAt(int floor)
    {
        _stops.Remove(floor);
        _visitedFloors.Add(floor);
        if (_stops.Count == 0)
        {
            Direction = Direction.Idle;
        }

        return floor;
    }
}
