namespace ParkingGarage.Domain;

/// <summary>
/// Calculates parking fees using configured billing boundaries.
/// </summary>
public sealed class FeeCalculator : IFeeCalculator
{
    private readonly FeeOptions _options;

    public FeeCalculator(FeeOptions options)
    {
        _options = options;
    }

    public decimal Calculate(DateTimeOffset entryTime, DateTimeOffset exitTime)
    {
        var parked = exitTime.ToUniversalTime() - entryTime.ToUniversalTime();
        // Clock skew should not produce a negative fee.
        if (parked <= TimeSpan.Zero)
        {
            return 0m;
        }

        var chargeable = parked - _options.FreePeriod;
        if (chargeable <= TimeSpan.Zero)
        {
            return 0m;
        }

        // Billing counts every partial hour as a full hour.
        var startedHours = chargeable.Ticks / TimeSpan.TicksPerHour;
        if (chargeable.Ticks % TimeSpan.TicksPerHour != 0)
        {
            startedHours++;
        }

        var hoursPerDay = _options.BillingDay.Ticks / TimeSpan.TicksPerHour;
        var fullDays = startedHours / hoursPerDay;
        var remainingHours = startedHours % hoursPerDay;
        // Complete days use the daily maximum; only the leftover hours need a cap.
        var remainingFee = Math.Min(
            _options.DailyMaximum,
            remainingHours * _options.HourlyRate);

        return (fullDays * _options.DailyMaximum) + remainingFee;
    }
}
