namespace ParkingGarage.Api;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using ParkingGarage.Domain;

/// <summary>
/// Maps known failures to stable HTTP Problem Details responses.
/// </summary>
public sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            InvalidPlateException => (StatusCodes.Status400BadRequest, "Invalid license plate"),
            GarageFullException => (StatusCodes.Status409Conflict, "Garage full"),
            PlateAlreadyInsideException => (StatusCodes.Status409Conflict,
                "License plate already inside"),
            CarNotInsideException => (StatusCodes.Status404NotFound, "Car not inside"),
            DbUpdateException dbUpdateException
                when IsSerializationFailure(dbUpdateException) =>
                (StatusCodes.Status409Conflict, "Database conflict"),
            PostgresException postgresException
                when postgresException.SqlState == PostgresErrorCodes.SerializationFailure =>
                (StatusCodes.Status409Conflict, "Database conflict"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = status,
                Title = title,
                // Do not expose internal exception details to API clients.
                Detail = status == StatusCodes.Status500InternalServerError
                    ? null
                    : exception.Message
            },
            cancellationToken);

        return true;
    }

    private static bool IsSerializationFailure(DbUpdateException exception)
    {
        // PostgreSQL may wrap serialization and deadlock errors in several exception layers.
        var innerException = exception.InnerException;
        while (innerException is not null)
        {
            if (innerException is PostgresException postgresException
                && postgresException.SqlState is
                    PostgresErrorCodes.SerializationFailure
                    or PostgresErrorCodes.DeadlockDetected)
            {
                return true;
            }

            innerException = innerException.InnerException;
        }

        return false;
    }
}
