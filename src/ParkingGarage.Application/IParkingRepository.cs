namespace ParkingGarage.Application;

using ParkingGarage.Domain;

/// <summary>
/// Provides persistent access to parking sessions.
/// </summary>
public interface IParkingRepository
{
    Task AddAsync(ParkingSession session, CancellationToken cancellationToken);

    Task UpdateAsync(ParkingSession session, CancellationToken cancellationToken);

    Task<int> GetActiveCountAsync(CancellationToken cancellationToken);

    Task<ParkingSession?> GetActiveByLicensePlateAsync(
        string licensePlate,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ParkingSession>> GetActiveAsync(
        CancellationToken cancellationToken);
}
