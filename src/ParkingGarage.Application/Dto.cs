namespace ParkingGarage.Application;

public sealed record EntryDto(
    string LicensePlate,
    DateTimeOffset EntryTime);

public sealed record ExitDto(
    string LicensePlate,
    DateTimeOffset EntryTime,
    DateTimeOffset ExitTime,
    TimeSpan Duration,
    decimal Fee);

public sealed record StatusSessionDto(
    string LicensePlate,
    DateTimeOffset EntryTime);

public sealed record StatusDto(
    int Capacity,
    int FreeSpaces,
    IReadOnlyCollection<StatusSessionDto> Cars);
