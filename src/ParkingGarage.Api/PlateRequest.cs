namespace ParkingGarage.Api;

/// <summary>
/// Contains the license plate sent to entry and exit endpoints.
/// </summary>
public sealed record PlateRequest(string LicensePlate);
