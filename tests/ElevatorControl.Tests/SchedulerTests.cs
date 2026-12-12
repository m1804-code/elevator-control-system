using ElevatorControl.Scheduling;
using ElevatorControl.Travel;

namespace ElevatorControl.Tests;

public sealed class SchedulerTests
{
    [Fact]
    public void Scheduler_picks_the_nearest_idle_elevator()
    {
        // Story: two idle cars, A on 1 and B on 8. The call is on 7.
        var building = Scenario.Build(
            10,
            new NearestElevatorScheduler(),
            new ScanTravelPolicy(),
            ("A", 1),
            ("B", 8));

        var assigned = building.RequestHallCall(7, Direction.Up);

        Assert.NotNull(assigned);
        Assert.Equal("B", assigned!.Id);

        building.RunUntilIdle();

        Assert.Equal(7, building.Elevator("B").CurrentFloor);
        Assert.Equal(1, building.Elevator("A").CurrentFloor);
    }

    [Fact]
    public void Direction_aware_scheduler_prefers_an_elevator_already_heading_towards_the_call()
    {
        // Story: A is already going up from 8 to 10. B is idle on 1.
        // A call on 6 wants to go down. A is closer, but it is moving away.
        var building = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 8),
            ("B", 1));

        building.SelectFloor("A", 10);
        building.Tick();

        var assigned = building.RequestHallCall(6, Direction.Down);

        Assert.NotNull(assigned);
        Assert.Equal("B", assigned!.Id);
    }

    [Fact]
    public void The_same_building_can_run_with_two_different_schedulers()
    {
        // Story: identical buildings, identical calls, two scheduling rules.
        // Nearest sends A (distance 3); direction-aware sends B (idle and can serve).
        var nearest = Scenario.Build(
            10,
            new NearestElevatorScheduler(),
            new ScanTravelPolicy(),
            ("A", 8),
            ("B", 1));
        var directionAware = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 8),
            ("B", 1));

        foreach (var building in new[] { nearest, directionAware })
        {
            building.SelectFloor("A", 10);
            building.Tick();
        }

        var nearestAssignment = nearest.RequestHallCall(6, Direction.Down);
        var directionAwareAssignment = directionAware.RequestHallCall(6, Direction.Down);

        Assert.Equal("A", nearestAssignment!.Id);
        Assert.Equal("B", directionAwareAssignment!.Id);
    }
}
