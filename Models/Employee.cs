using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePlayground.Models;

/// <summary>
/// EF Core entity representing a row in the Employees table.
/// </summary>
public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int? ManagerId { get; set; }

    public Employee? Manager { get; set; }
    public ICollection<Employee> Subordinates { get; set; } = [];
}