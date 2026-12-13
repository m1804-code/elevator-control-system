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
    public void Direction_aware_scheduler_does_not_send_a_car_that_is_moving_away()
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
    public void Direction_aware_scheduler_keeps_a_car_that_is_already_heading_towards_the_call()
    {
        // Story: A is going up from 7 to 10. A call on 9 also wants to go up.
        // A is on the way, so it should keep the call even though B is idle.
        var building = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 7),
            ("B", 1));

        building.SelectFloor("A", 10);
        building.Tick();

        var assigned = building.RequestHallCall(9, Direction.Up);

        Assert.NotNull(assigned);
        Assert.Equal("A", assigned!.Id);
    }

    [Fact]
    public void An_empty_car_is_idle_for_the_next_call()
    {
        // Story: A arrives at 9 with no stops left. It must report Idle,
        // otherwise the scheduler treats an empty car as still committed to Up.
        var building = Scenario.Build(
            10,
            new DirectionAwareScheduler(),
            new ScanTravelPolicy(),
            ("A", 8),
            ("B", 2));

        building.SelectFloor("A", 9);
        building.Tick();

        Assert.Equal(Direction.Idle, building.Elevator("A").Direction);

        var assigned = building.RequestHallCall(9, Direction.Down);

        Assert.NotNull(assigned);
        Assert.Equal("A", assigned!.Id);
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

        Assert.NotNull(nearestAssignment);
        Assert.NotNull(directionAwareAssignment);
        Assert.Equal("A", nearestAssignment!.Id);
        Assert.Equal("B", directionAwareAssignment!.Id);

        nearest.RunUntilIdle();
        directionAware.RunUntilIdle();

        Assert.Equal(new[] { 10, 6 }, nearest.Elevator("A").VisitedFloors);
        Assert.Equal(new[] { 10 }, directionAware.Elevator("A").VisitedFloors);
        Assert.Equal(new[] { 6 }, directionAware.Elevator("B").VisitedFloors);
    }
}
