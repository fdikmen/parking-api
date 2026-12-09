namespace ParkingGarage.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public sealed class ParkingGarageDbContextFactory
    : IDesignTimeDbContextFactory<ParkingGarageDbContext>
{
    public ParkingGarageDbContext CreateDbContext(string[] args)
    {
        // Migrations use this local connection when no application host is running.
        var options = new DbContextOptionsBuilder<ParkingGarageDbContext>()
            .UseNpgsql("Host=localhost;Database=parkinggarage;Username=postgres;Password=postgres")
            .Options;

        return new ParkingGarageDbContext(options);
    }
}
