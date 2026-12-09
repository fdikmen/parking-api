namespace ParkingGarage.Domain;

/// <summary>
/// Defines tariff values that can be changed through configuration.
/// </summary>
public sealed class FeeOptions
{
    public TimeSpan FreePeriod { get; init; } = TimeSpan.FromMinutes(30);

    public decimal HourlyRate { get; init; } = 2m;

    public decimal DailyMaximum { get; init; } = 15m;

    public TimeSpan BillingDay { get; init; } = TimeSpan.FromHours(24);
}
