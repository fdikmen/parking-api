namespace ParkingGarage.Tests;

using ParkingGarage.Domain;

public class FeeCalculatorTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1799, 0)]
    [InlineData(1800, 0)]
    [InlineData(1801, 2)]
    [InlineData(3599, 2)]
    [InlineData(3600, 2)]
    [InlineData(3601, 2)]
    [InlineData(5400, 2)]
    [InlineData(5401, 4)]
    [InlineData(27000, 14)]
    [InlineData(28800, 15)]
    [InlineData(86400, 15)]
    [InlineData(86401, 15)]
    [InlineData(88201, 17)]
    [InlineData(172800, 30)]
    [InlineData(176400, 32)]
    public void Calculate_ReturnsExpectedFee(int parkedSeconds, decimal expectedFee)
    {
        var entryTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var exitTime = entryTime.AddSeconds(parkedSeconds);
        var calculator = new FeeCalculator(new FeeOptions());

        var fee = calculator.Calculate(entryTime, exitTime);

        Assert.Equal(expectedFee, fee);
    }

    [Fact]
    public void Calculate_WhenExitIsBeforeEntry_ReturnsZero()
    {
        var entryTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var exitTime = entryTime.AddMinutes(-1);
        var calculator = new FeeCalculator(new FeeOptions());

        var fee = calculator.Calculate(entryTime, exitTime);

        Assert.Equal(0m, fee);
    }
}
