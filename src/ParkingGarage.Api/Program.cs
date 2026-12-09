using Microsoft.EntityFrameworkCore;
using ParkingGarage.Api;
using ParkingGarage.Application;
using ParkingGarage.Domain;
using ParkingGarage.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var capacity = builder.Configuration.GetValue<int>("Garage:Capacity");
if (capacity <= 0)
{
    // An invalid capacity could silently break entry rules, so fail startup.
    throw new InvalidOperationException("Garage:Capacity must be greater than zero.");
}

builder.Services.Configure<FeeOptions>(builder.Configuration.GetSection("Fee"));
builder.Services.AddSingleton<IFeeCalculator>(serviceProvider =>
{
    var options = builder.Configuration.GetSection("Fee").Get<FeeOptions>() ?? new FeeOptions();
    return new FeeCalculator(options);
});
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IParkingRepository>(serviceProvider =>
    new ParkingRepository(
        serviceProvider.GetRequiredService<ParkingGarageDbContext>(),
        capacity));
builder.Services.AddScoped<IParkingService>(serviceProvider =>
    new ParkingService(
        serviceProvider.GetRequiredService<IParkingRepository>(),
        serviceProvider.GetRequiredService<IFeeCalculator>(),
        serviceProvider.GetRequiredService<TimeProvider>(),
        capacity));
builder.Services.AddDbContext<ParkingGarageDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/entries", async (
    PlateRequest request,
    IParkingService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.EnterAsync(request.LicensePlate, cancellationToken);
    return Results.Ok(result);
});

app.MapPost("/exits", async (
    PlateRequest request,
    IParkingService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.ExitAsync(request.LicensePlate, cancellationToken);
    return Results.Ok(result);
});

app.MapGet("/status", async (
    IParkingService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.GetStatusAsync(cancellationToken);
    return Results.Ok(result);
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ParkingGarageDbContext>();
    // Keep the database schema current whenever the API starts.
    await db.Database.MigrateAsync();
}

app.Run();
