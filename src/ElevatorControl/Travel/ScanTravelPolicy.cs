namespace ElevatorControl.Travel;

public sealed class ScanTravelPolicy : ITravelPolicy
{
    public int? SelectNextStop(int currentFloor, Direction direction, IReadOnlyCollection<int> stops)
    {
        if (stops.Count == 0)
        {
            return null;
        }

        if (direction == Direction.Up)
        {
            var above = stops.Where(floor => floor >= currentFloor).ToList();
            return above.Count > 0 ? above.Min() : stops.Max();
        }

        if (direction == Direction.Down)
        {
            var below = stops.Where(floor => floor <= currentFloor).ToList();
            return below.Count > 0 ? below.Max() : stops.Min();
        }

        return stops
            .OrderBy(floor => Math.Abs(floor - currentFloor))
            .ThenBy(floor => floor)
            .First();
    }
}
