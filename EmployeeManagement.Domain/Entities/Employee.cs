
namespace EmployeeManagement.Domain.Entities;

public class Employee
{
    public int EmployeeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    // Navigation property: One employee has many skills
    public ICollection<EmployeeSkill> Skills { get; set; }
        = new List<EmployeeSkill>();
}
