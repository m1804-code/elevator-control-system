namespace ElevatorControl.Travel;

public interface ITravelPolicy
{
    /// <summary>
    /// Chooses the next stop for a car.
    /// Returns null only when there are no stops; otherwise the result is a member of the set.
    /// </summary>
    int? SelectNextStop(int currentFloor, Direction direction, IReadOnlyCollection<int> stops);
}
