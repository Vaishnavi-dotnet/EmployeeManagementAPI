
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Business.DTOs;

public class EmployeePatchDto
{
    [StringLength(100)]
    public string? Name { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }
}
