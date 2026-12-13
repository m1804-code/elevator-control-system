namespace ElevatorControl.Scheduling;

public sealed class DirectionAwareScheduler : IElevatorScheduler
{
    public Elevator SelectElevator(HallCall call, IReadOnlyList<Elevator> elevators)
    {
        return elevators
            .OrderBy(elevator => Cost(elevator, call))
            .ThenBy(elevator => elevator.Direction == Direction.Idle ? 0 : 1)
            .ThenBy(elevator => elevator.Id, StringComparer.Ordinal)
            .First();
    }

    private static int Cost(Elevator elevator, HallCall call)
    {
        var distance = Math.Abs(elevator.CurrentFloor - call.Floor);
        if (distance == 0)
        {
            return 0;
        }

        if (elevator.Direction == Direction.Idle)
        {
            return distance;
        }

        var sameDirection = elevator.Direction == call.Direction;
        var callIsAhead = elevator.Direction == Direction.Up
            ? call.Floor >= elevator.CurrentFloor
            : call.Floor <= elevator.CurrentFloor;

        return sameDirection && callIsAhead ? distance : distance + elevator.FloorCount;
    }
}
