namespace EmployeePlayground.Models;

/// <summary>
/// Flat DTO used for direct queries
/// </summary>
public class EmployeeFlat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ManagerId { get; set; }
}