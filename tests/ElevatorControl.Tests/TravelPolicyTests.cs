using ElevatorControl.Scheduling;
using ElevatorControl.Travel;

namespace ElevatorControl.Tests;

public sealed class TravelPolicyTests
{
    [Fact]
    public void Scan_policy_finishes_the_current_direction_before_reversing()
    {
        // Story: the car is on 6 going up. Two more stops appear: 9 above and 4 below.
        // A lift should finish the upward trip, then turn back for 4.
        var building = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 5));

        building.RequestHallCall(6, Direction.Up);
        building.Tick();
        building.SelectFloor("A", 9);
        building.SelectFloor("A", 4);

        building.RunUntilIdle();

        Assert.Equal(new[] { 6, 9, 4 }, building.Elevator("A").VisitedFloors);
    }

    [Fact]
    public void The_same_building_can_run_with_two_different_travel_policies()
    {
        // Story: same car, same stops. The only difference is how it chooses the next stop.
        var scan = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 5));
        var nearest = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new NearestStopPolicy(),
            ("A", 5));

        foreach (var building in new[] { scan, nearest })
        {
            building.RequestHallCall(6, Direction.Up);
            building.Tick();
            building.SelectFloor("A", 9);
            building.SelectFloor("A", 4);
        }

        scan.RunUntilIdle();
        nearest.RunUntilIdle();

        Assert.Equal(new[] { 6, 9, 4 }, scan.Elevator("A").VisitedFloors);
        Assert.Equal(new[] { 6, 4, 9 }, nearest.Elevator("A").VisitedFloors);
    }
}
