namespace ElevatorControl.Scheduling;

public interface IElevatorScheduler
{
    /// <summary>
    /// Chooses the car that should serve a hall call.
    /// The building guarantees at least one elevator, so the result is non-null.
    /// </summary>
    Elevator SelectElevator(HallCall call, IReadOnlyList<Elevator> elevators);
}
