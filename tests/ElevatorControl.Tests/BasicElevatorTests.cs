namespace ElevatorControl.Tests;

public sealed class BasicElevatorTests
{
    [Fact]
    public void Single_elevator_answers_a_hall_call_and_arrives_at_the_requested_floor()
    {
        // Story: one elevator starts on floor 1. A passenger on floor 4 presses Up.
        var building = Scenario.Build(10, ("A", 1));

        var assigned = building.RequestHallCall(4, Direction.Up);

        Assert.NotNull(assigned);
        Assert.Equal("A", assigned!.Id);

        building.Advance(3);

        Assert.Equal(3, building.TickCount);
        Assert.Equal(4, building.Elevator("A").CurrentFloor);
        Assert.Empty(building.OutstandingCalls);
        Assert.Equal(new[] { 4 }, building.Elevator("A").VisitedFloors);
    }

    [Fact]
    public void Several_calls_from_different_floors_are_served_in_travel_order()
    {
        // Story: calls arrive on 6, 3 and 8 while the car is on 1.
        // The car starts on 1 and will go up, so it should serve them in ascending order.
        var building = Scenario.Build(10, ("A", 1));

        building.RequestHallCall(6, Direction.Up);
        building.RequestHallCall(3, Direction.Up);
        building.RequestHallCall(8, Direction.Up);

        building.RunUntilIdle();

        Assert.Equal(new[] { 3, 6, 8 }, building.Elevator("A").VisitedFloors);
    }

    [Fact]
    public void A_car_call_adds_a_stop()
    {
        // Story: a passenger enters on 1 and selects 6 from inside the car.
        var building = Scenario.Build(10, ("A", 1));

        building.SelectFloor("A", 6);
        building.RunUntilIdle();

        Assert.Equal(new[] { 6 }, building.Elevator("A").VisitedFloors);
    }
}
