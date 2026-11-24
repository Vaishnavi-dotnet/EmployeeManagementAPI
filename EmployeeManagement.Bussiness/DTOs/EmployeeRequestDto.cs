
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Business.DTOs;

public class EmployeeRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [MinLength(3, ErrorMessage = "An employee must have at least 3 skills.")]
    public List<string> Skills { get; set; } = new();
}
