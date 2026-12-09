namespace ParkingGarage.Tests;

using Microsoft.Extensions.Time.Testing;
using ParkingGarage.Application;
using ParkingGarage.Domain;

public class ParkingServiceTests
{
    [Fact]
    public async Task EnterAsync_AvailableGarage_AddsNormalizedSession()
    {
        var repository = new FakeParkingRepository();
        var timeProvider = new FakeTimeProvider(
            new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var service = CreateService(repository, timeProvider, capacity: 50);

        var result = await service.EnterAsync("  abc-123  ", CancellationToken.None);

        Assert.Equal("ABC-123", result.LicensePlate);
        Assert.Equal(timeProvider.GetUtcNow(), result.EntryTime);
        Assert.Single(repository.Sessions);
    }

    [Fact]
    public async Task EnterAsync_GarageFull_ThrowsGarageFullException()
    {
        var repository = new FakeParkingRepository
        {
            Sessions =
            [
                CreateSession("ABC-1", new DateTimeOffset(2026, 1, 1, 11, 0, 0, TimeSpan.Zero))
            ]
        };
        var timeProvider = new FakeTimeProvider();
        var service = CreateService(repository, timeProvider, capacity: 1);

        await Assert.ThrowsAsync<GarageFullException>(
            () => service.EnterAsync("XYZ-9", CancellationToken.None));
    }

    [Fact]
    public async Task EnterAsync_DuplicatePlateInside_ThrowsPlateAlreadyInsideException()
    {
        var repository = new FakeParkingRepository
        {
            Sessions =
            [
                CreateSession("ABC-123", new DateTimeOffset(2026, 1, 1, 11, 0, 0, TimeSpan.Zero))
            ]
        };
        var timeProvider = new FakeTimeProvider();
        var service = CreateService(repository, timeProvider, capacity: 50);

        await Assert.ThrowsAsync<PlateAlreadyInsideException>(
            () => service.EnterAsync(" abc-123 ", CancellationToken.None));
    }

    [Fact]
    public async Task ExitAsync_CarNotInside_ThrowsCarNotInsideException()
    {
        var repository = new FakeParkingRepository();
        var timeProvider = new FakeTimeProvider();
        var service = CreateService(repository, timeProvider, capacity: 50);

        await Assert.ThrowsAsync<CarNotInsideException>(
            () => service.ExitAsync("ABC-123", CancellationToken.None));
    }

    [Fact]
    public async Task ExitAsync_CarInside_ReturnsDurationAndFee()
    {
        var entryTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        var repository = new FakeParkingRepository
        {
            Sessions = [CreateSession("ABC-123", entryTime)]
        };
        var timeProvider = new FakeTimeProvider(entryTime.AddMinutes(90));
        var service = CreateService(repository, timeProvider, capacity: 50);

        var result = await service.ExitAsync(" abc-123 ", CancellationToken.None);

        Assert.Equal(TimeSpan.FromMinutes(90), result.Duration);
        Assert.Equal(2m, result.Fee);
        Assert.Equal(timeProvider.GetUtcNow(), result.ExitTime);
    }

    [Fact]
    public async Task EnterAsync_PlateWithWhitespaceAndLowercase_NormalizesPlate()
    {
        var repository = new FakeParkingRepository();
        var timeProvider = new FakeTimeProvider();
        var service = CreateService(repository, timeProvider, capacity: 50);

        await service.EnterAsync("  ab12 cd  ", CancellationToken.None);

        Assert.Equal("AB12 CD", repository.Sessions.Single().LicensePlate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EnterAsync_InvalidPlate_ThrowsInvalidPlateException(string plate)
    {
        var repository = new FakeParkingRepository();
        var timeProvider = new FakeTimeProvider();
        var service = CreateService(repository, timeProvider, capacity: 50);

        await Assert.ThrowsAsync<InvalidPlateException>(
            () => service.EnterAsync(plate, CancellationToken.None));
    }

    private static ParkingService CreateService(
        FakeParkingRepository repository,
        FakeTimeProvider timeProvider,
        int capacity)
    {
        return new ParkingService(
            repository,
            new FeeCalculator(new FeeOptions()),
            timeProvider,
            capacity);
    }

    private static ParkingSession CreateSession(string plate, DateTimeOffset entryTime)
    {
        return new ParkingSession(Guid.NewGuid(), plate, entryTime);
    }

    private sealed class FakeParkingRepository : IParkingRepository
    {
        public List<ParkingSession> Sessions { get; set; } = [];

        public Task AddAsync(ParkingSession session, CancellationToken cancellationToken)
        {
            Sessions.Add(session);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(ParkingSession session, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public Task<int> GetActiveCountAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(Sessions.Count(session => session.ExitTime is null));
        }

        public Task<ParkingSession?> GetActiveByLicensePlateAsync(
            string licensePlate,
            CancellationToken cancellationToken)
        {
            var session = Sessions.SingleOrDefault(
                item => item.ExitTime is null
                    && item.LicensePlate.Equals(licensePlate, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(session);
        }

        public Task<IReadOnlyCollection<ParkingSession>> GetActiveAsync(
            CancellationToken cancellationToken)
        {
            IReadOnlyCollection<ParkingSession> sessions =
                Sessions.Where(session => session.ExitTime is null).ToArray();
            return Task.FromResult(sessions);
        }
    }
}
