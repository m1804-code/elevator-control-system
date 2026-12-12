namespace ElevatorControl.Travel;

public sealed class NearestStopPolicy : ITravelPolicy
{
    public int? SelectNextStop(int currentFloor, Direction direction, IReadOnlyCollection<int> stops)
    {
        if (stops.Count == 0)
        {
            return null;
        }

        return stops
            .OrderBy(floor => Math.Abs(floor - currentFloor))
            .ThenBy(floor => floor)
            .First();
    }
}
