using EmployeePlayground.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeePlayground.Services;

/// <summary>
/// Applies pending migrations and seeds test data on application startup.
/// </summary>
public class DatabaseInitializer(IServiceProvider services, ILogger<DatabaseInitializer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
        await db.Database.MigrateAsync(stoppingToken);
        logger.LogInformation("Database migrations applied.");

        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedIfEmptyAsync(ct: stoppingToken);
    }
}