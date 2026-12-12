namespace ElevatorControl.Scheduling;

public interface IElevatorScheduler
{
    Elevator? SelectElevator(HallCall call, IReadOnlyList<Elevator> elevators);
}
