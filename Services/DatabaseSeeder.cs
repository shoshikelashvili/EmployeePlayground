using System.Data;
using EmployeePlayground.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeePlayground.Services;

/// <summary>
/// Seeds the Employees table with test data on first run.
/// Uses <see cref="SqlBulkCopy"/> for fast bulk insertion.
/// </summary>
public class DatabaseSeeder(EmployeeDbContext db, ILogger<DatabaseSeeder> logger)
{
    private const int DefaultCount = 1_000_000;

    /// <summary>
    /// Seeds the database with <paramref name="count"/> employees if the table is empty.
    /// Generates a random tree: employee 1 is the root, each subsequent employee
    /// gets a random manager from those already created.
    /// </summary>
    public async Task SeedIfEmptyAsync(int count = DefaultCount, CancellationToken ct = default)
    {
        if (await db.Employees.AnyAsync(ct))
        {
            logger.LogInformation("Database already contains employees — skipping seed.");
            return;
        }

        logger.LogInformation("Seeding {Count} employees...", count);

        var random = new Random();
        using var table = BuildDataTable(count, random);
        await BulkInsertAsync(table, ct);

        logger.LogInformation("Seeded {Count} employees.", count);
    }

    private static DataTable BuildDataTable(int count, Random random)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("ManagerId", typeof(int));
        table.Columns.Add("Name", typeof(string));

        // Employee 1 is the root (no manager).
        // Each subsequent employee gets a random manager from those already created,
        // producing a realistic tree of varying depth and breadth.
        var ids = new int[count];

        for (var i = 0; i < count; i++)
        {
            ids[i] = i + 1;
            var row = table.NewRow();
            row["Id"] = i + 1;
            row["ManagerId"] = i == 0 ? DBNull.Value : ids[random.Next(0, i)];
            row["Name"] = $"Employee {i + 1}";
            table.Rows.Add(row);
        }

        return table;
    }

    private async Task BulkInsertAsync(DataTable table, CancellationToken ct)
    {
        var connectionString = db.Database.GetConnectionString()
            ?? throw new InvalidOperationException("No connection string configured.");

        using var bulkCopy = new SqlBulkCopy(connectionString);
        bulkCopy.DestinationTableName = "Employees";
        bulkCopy.BatchSize = 50_000;
        bulkCopy.BulkCopyTimeout = 600;

        bulkCopy.ColumnMappings.Add("Id", "Id");
        bulkCopy.ColumnMappings.Add("ManagerId", "ManagerId");
        bulkCopy.ColumnMappings.Add("Name", "Name");

        await bulkCopy.WriteToServerAsync(table, ct);
    }
}