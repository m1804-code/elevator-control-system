using ElevatorControl.Scheduling;
using ElevatorControl.Travel;

namespace ElevatorControl.Tests;

internal static class Scenario
{
    public static Building Build(int floors = 10, params (string Id, int Floor)[] elevators)
    {
        return Build(floors, new DirectionAwareScheduler(), new ScanTravelPolicy(), elevators);
    }

    public static Building Build(
        int floors,
        IElevatorScheduler scheduler,
        ITravelPolicy travelPolicy,
        params (string Id, int Floor)[] elevators)
    {
        var cars = elevators
            .Select(elevator => new Elevator(elevator.Id, elevator.Floor, floors, travelPolicy))
            .ToArray();

        return new Building(floors, cars, scheduler);
    }

    public static Elevator Elevator(this Building building, string id)
    {
        return building.Elevators.Single(elevator => elevator.Id == id);
    }

    public static void RunUntilIdle(this Building building, int maxTicks = 100)
    {
        for (var i = 0; i < maxTicks && !building.IsIdle; i++)
        {
            building.Tick();
        }

        Assert.True(building.IsIdle, $"The building did not become idle within {maxTicks} ticks.");
    }
}
