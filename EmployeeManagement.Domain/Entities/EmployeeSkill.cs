
namespace EmployeeManagement.Domain.Entities;

public class EmployeeSkill
{
    public int EmployeeSkillId { get; set; }

    public int EmployeeId { get; set; }

    public string SkillName { get; set; } = string.Empty;

    // Navigation property
    public Employee Employee { get; set; } = null!;
}
