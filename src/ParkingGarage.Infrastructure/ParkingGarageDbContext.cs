namespace ParkingGarage.Infrastructure;

using Microsoft.EntityFrameworkCore;
using ParkingGarage.Domain;

/// <summary>
/// Stores parking sessions and their database model rules.
/// </summary>
public sealed class ParkingGarageDbContext : DbContext
{
    public ParkingGarageDbContext(DbContextOptions<ParkingGarageDbContext> options)
        : base(options)
    {
    }

    public DbSet<ParkingSession> ParkingSessions => Set<ParkingSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var session = modelBuilder.Entity<ParkingSession>();

        session.ToTable("ParkingSessions");
        session.HasKey(item => item.Id);
        session.Property(item => item.LicensePlate)
            .IsRequired()
            .HasMaxLength(32);
        session.Property(item => item.EntryTime).IsRequired();
        session.Property(item => item.ExitTime);
        session.Property(item => item.Fee).HasColumnType("numeric(18,2)");

        // The index allows only one active session for the same plate.
        session.HasIndex(item => item.LicensePlate)
            .IsUnique()
            .HasFilter("\"ExitTime\" IS NULL");
    }
}
