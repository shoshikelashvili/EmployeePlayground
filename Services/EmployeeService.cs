using EmployeePlayground.Data;
using EmployeePlayground.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EmployeePlayground.Services;

public class EmployeeService(EmployeeDbContext db) : IEmployeeService
{
    /// <summary>
    /// Retrieves an employee and their full subordinate tree using a single recursive query,
    /// then assembles the nested tree structure in memory.
    /// </summary>
    public async Task<EmployeeResponse?> GetEmployeeWithSubordinatesAsync(int id, CancellationToken ct = default)
    {
        const string sql = """
            WITH EmployeeCTE AS (
                SELECT Id, Name, ManagerId
                FROM Employees
                WHERE Id = {0}
            
                UNION ALL
            
                SELECT e.Id, e.Name, e.ManagerId
                FROM Employees e
                INNER JOIN EmployeeCTE cte ON e.ManagerId = cte.Id
            )
            SELECT Id, Name, ManagerId FROM EmployeeCTE
            OPTION (MAXRECURSION 0)
            """;


        var flatRows = await db.Database
            .SqlQueryRaw<EmployeeFlat>(sql, new SqlParameter("@id", id))
            .ToListAsync(ct);

        return BuildTree(flatRows, id);
    }

    /// <summary>
    /// Builds a nested tree from flat rows
    /// </summary>
    private static EmployeeResponse? BuildTree(List<EmployeeFlat> flatRows, int rootId)
    {
        // Create response nodes for each flat row
        var lookup = new Dictionary<int, EmployeeResponse>(flatRows.Count);
        foreach (var row in flatRows)
        {
            lookup[row.Id] = new EmployeeResponse
            {
                Id = row.Id,
                Name = row.Name,
                ManagerId = row.ManagerId
            };
        }

        // Wire up parent-child relationships
        EmployeeResponse? root = null;
        foreach (var row in flatRows)
        {
            var node = lookup[row.Id];

            if (node.Id == rootId)
            {
                root = node;
            }
            else if (row.ManagerId is not null && lookup.TryGetValue(row.ManagerId.Value, out var parent))
            {
                parent.Subordinates.Add(node);
            }
        }

        return root;
    }
}