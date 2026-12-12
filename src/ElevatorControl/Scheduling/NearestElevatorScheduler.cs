namespace ElevatorControl.Scheduling;

public sealed class NearestElevatorScheduler : IElevatorScheduler
{
    public Elevator? SelectElevator(HallCall call, IReadOnlyList<Elevator> elevators)
    {
        return elevators
            .OrderBy(elevator => Math.Abs(elevator.CurrentFloor - call.Floor))
            .ThenBy(elevator => elevator.Direction == Direction.Idle ? 0 : 1)
            .ThenBy(elevator => elevator.Id, StringComparer.Ordinal)
            .FirstOrDefault();
    }
}
