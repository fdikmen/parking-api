namespace ParkingGarage.Domain;

/// <summary>
/// Calculates the fee for a parking visit.
/// </summary>
public interface IFeeCalculator
{
    decimal Calculate(DateTimeOffset entryTime, DateTimeOffset exitTime);
}
