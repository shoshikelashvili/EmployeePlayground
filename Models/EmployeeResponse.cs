namespace EmployeePlayground.Models;

/// <summary>
/// API response DTO representing an employee and their full subordinate tree.
/// </summary>
public class EmployeeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ManagerId { get; set; }
    public List<EmployeeResponse> Subordinates { get; set; } = [];
}