
namespace EmployeeManagement.Business.DTOs;

public class EmployeeResponseDto
{
    public int EmployeeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public List<string> Skills { get; set; } = new();
}
