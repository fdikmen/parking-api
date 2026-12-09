namespace ParkingGarage.Application;

/// <summary>
/// Defines parking operations used by the API.
/// </summary>
public interface IParkingService
{
    Task<EntryDto> EnterAsync(string licensePlate, CancellationToken cancellationToken);

    Task<ExitDto> ExitAsync(string licensePlate, CancellationToken cancellationToken);

    Task<StatusDto> GetStatusAsync(CancellationToken cancellationToken);
}
