namespace ParkingGarage.Infrastructure;

using System.Data;
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application;
using ParkingGarage.Domain;

/// <summary>
/// Reads and writes parking sessions through Entity Framework.
/// </summary>
public sealed class ParkingRepository : IParkingRepository
{
    private readonly ParkingGarageDbContext _context;
    private readonly int _capacity;

    public ParkingRepository(ParkingGarageDbContext context, int capacity)
    {
        _context = context;
        _capacity = capacity;
    }

    public async Task AddAsync(
        ParkingSession session,
        CancellationToken cancellationToken)
    {
        // Serializable transactions keep duplicate and capacity checks consistent.
        await using var transaction = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        // Check again inside the transaction to prevent duplicate active entries.
        var existing = await _context.ParkingSessions.AnyAsync(
            item => item.ExitTime == null
                && item.LicensePlate == session.LicensePlate,
            cancellationToken);
        if (existing)
        {
            throw new PlateAlreadyInsideException();
        }

        var activeCount = await _context.ParkingSessions.CountAsync(
            item => item.ExitTime == null,
            cancellationToken);
        if (activeCount >= _capacity)
        {
            throw new GarageFullException();
        }

        _context.ParkingSessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        ParkingSession session,
        CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> GetActiveCountAsync(CancellationToken cancellationToken)
    {
        return _context.ParkingSessions.CountAsync(
            item => item.ExitTime == null,
            cancellationToken);
    }

    public Task<ParkingSession?> GetActiveByLicensePlateAsync(
        string licensePlate,
        CancellationToken cancellationToken)
    {
        return _context.ParkingSessions
            .Where(item => item.ExitTime == null
                && item.LicensePlate == licensePlate)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<ParkingSession>> GetActiveAsync(
        CancellationToken cancellationToken)
    {
        return await _context.ParkingSessions
            .Where(item => item.ExitTime == null)
            .ToArrayAsync(cancellationToken);
    }
}
