namespace ParkingGarage.Application;

using ParkingGarage.Domain;

/// <summary>
/// Applies parking entry and exit rules to the repository.
/// </summary>
public sealed class ParkingService : IParkingService
{
    private readonly IParkingRepository _repository;
    private readonly IFeeCalculator _feeCalculator;
    private readonly TimeProvider _timeProvider;
    private readonly int _capacity;

    public ParkingService(
        IParkingRepository repository,
        IFeeCalculator feeCalculator,
        TimeProvider timeProvider,
        int capacity)
    {
        _repository = repository;
        _feeCalculator = feeCalculator;
        _timeProvider = timeProvider;
        _capacity = capacity;
    }

    public async Task<EntryDto> EnterAsync(
        string licensePlate,
        CancellationToken cancellationToken)
    {
        var normalizedPlate = NormalizePlate(licensePlate);

        // Check duplicate active visits before applying the capacity limit.
        var existing = await _repository.GetActiveByLicensePlateAsync(
            normalizedPlate,
            cancellationToken);
        if (existing is not null)
        {
            throw new PlateAlreadyInsideException();
        }

        var activeCount = await _repository.GetActiveCountAsync(cancellationToken);
        if (activeCount >= _capacity)
        {
            throw new GarageFullException();
        }

        var entryTime = _timeProvider.GetUtcNow();
        var session = new ParkingSession(Guid.NewGuid(), normalizedPlate, entryTime);
        await _repository.AddAsync(session, cancellationToken);

        return new EntryDto(normalizedPlate, entryTime);
    }

    public async Task<ExitDto> ExitAsync(
        string licensePlate,
        CancellationToken cancellationToken)
    {
        var normalizedPlate = NormalizePlate(licensePlate);
        var session = await _repository.GetActiveByLicensePlateAsync(
            normalizedPlate,
            cancellationToken);
        if (session is null)
        {
            throw new CarNotInsideException();
        }

        // Use one exit time for both the session duration and the fee calculation.
        var exitTime = _timeProvider.GetUtcNow();
        var fee = _feeCalculator.Calculate(session.EntryTime, exitTime);
        session.Close(exitTime, fee);
        await _repository.UpdateAsync(session, cancellationToken);

        return new ExitDto(
            normalizedPlate,
            session.EntryTime,
            exitTime,
            exitTime.ToUniversalTime() - session.EntryTime,
            fee);
    }

    public async Task<StatusDto> GetStatusAsync(CancellationToken cancellationToken)
    {
        var activeSessions = await _repository.GetActiveAsync(cancellationToken);
        var cars = activeSessions
            .Select(session => new StatusSessionDto(
                session.LicensePlate,
                session.EntryTime))
            .ToArray();

        return new StatusDto(
            _capacity,
            _capacity - cars.Length,
            cars);
    }

    private static string NormalizePlate(string licensePlate)
    {
        // Uppercase and trimming keep plate checks consistent across all operations.
        var normalized = licensePlate?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new InvalidPlateException();
        }

        return normalized;
    }
}
