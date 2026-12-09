namespace ParkingGarage.Domain;

/// <summary>
/// Base type for parking business rule violations.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }
}

public sealed class InvalidPlateException : DomainException
{
    public InvalidPlateException()
        : base("The license plate is invalid.")
    {
    }
}

public sealed class GarageFullException : DomainException
{
    public GarageFullException()
        : base("The garage is full.")
    {
    }
}

public sealed class PlateAlreadyInsideException : DomainException
{
    public PlateAlreadyInsideException()
        : base("A car with this license plate is already inside.")
    {
    }
}

public sealed class CarNotInsideException : DomainException
{
    public CarNotInsideException()
        : base("The car is not inside the garage.")
    {
    }
}
