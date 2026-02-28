using EmployeePlayground.Models;

namespace EmployeePlayground.Services;

public interface IEmployeeService
{
    /// <summary>
    /// Retrieves an employee and their full subordinate tree.
    /// Returns <c>null</c> if the employee does not exist.
    /// </summary>
    Task<EmployeeResponse?> GetEmployeeWithSubordinatesAsync(int id, CancellationToken ct = default);
}