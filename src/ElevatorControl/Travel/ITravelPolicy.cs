namespace ElevatorControl.Travel;

public interface ITravelPolicy
{
    int? SelectNextStop(int currentFloor, Direction direction, IReadOnlyCollection<int> stops);
}
