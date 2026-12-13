namespace ElevatorControl.Tests;

public sealed class EdgeCaseTests
{
    [Fact]
    public void Call_at_the_current_floor_is_served_without_moving()
    {
        // Story: the car is already on 3. Someone on 3 presses Up.
        // There is no reason to send the car on a round trip.
        var building = Scenario.Build(10, ("A", 3));

        building.RequestHallCall(3, Direction.Up);
        building.Tick();

        Assert.Equal(3, building.Elevator("A").CurrentFloor);
        Assert.Equal(new[] { 3 }, building.Elevator("A").VisitedFloors);
        Assert.Empty(building.OutstandingCalls);
    }

    [Fact]
    public void Duplicate_calls_are_served_once()
    {
        // Story: two people press the same button on floor 5 within the same tick.
        // The building should treat it as one call and one stop.
        var building = Scenario.Build(10, ("A", 1));

        building.RequestHallCall(5, Direction.Up);
        var duplicate = building.RequestHallCall(5, Direction.Up);

        Assert.Null(duplicate);
        Assert.Single(building.OutstandingCalls);

        building.RunUntilIdle();

        Assert.Equal(new[] { 5 }, building.Elevator("A").VisitedFloors);
    }

    [Fact]
    public void Invalid_floor_or_unknown_elevator_is_rejected()
    {
        // Story: invalid input should fail at the boundary, not later in the tick loop.
        var building = Scenario.Build(10, ("A", 1));

        Assert.Throws<ArgumentOutOfRangeException>(() => building.RequestHallCall(0, Direction.Up));
        Assert.Throws<ArgumentOutOfRangeException>(() => building.SelectFloor("A", 11));
        Assert.Throws<ArgumentException>(() => building.RequestHallCall(5, Direction.Idle));
        Assert.Throws<ArgumentException>(() => building.SelectFloor("Z", 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => building.Advance(-1));
    }
}
