namespace ParkingGarage.Domain;

/// <summary>
/// Represents one active or completed parking visit.
/// </summary>
public sealed class ParkingSession
{
    public Guid Id { get; }

    public string LicensePlate { get; }

    public DateTimeOffset EntryTime { get; }

    public DateTimeOffset? ExitTime { get; private set; }

    public decimal? Fee { get; private set; }

    public ParkingSession(Guid id, string licensePlate, DateTimeOffset entryTime)
    {
        Id = id;
        LicensePlate = licensePlate;
        EntryTime = entryTime.ToUniversalTime();
    }

    // Set the exit details together so the session is never partly closed.
    public void Close(DateTimeOffset exitTime, decimal fee)
    {
        ExitTime = exitTime.ToUniversalTime();
        Fee = fee;
    }
}
