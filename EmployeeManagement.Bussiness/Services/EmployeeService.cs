
using EmployeeManagement.Business.DTOs;
using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Domain.Interfaces;


namespace EmployeeManagement.Business.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EmployeeResponseDto>> GetAllAsync()
    {
        var employees = await _repository.GetAllAsync();

        return employees.Select(MapToResponse).ToList();
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);

        return employee == null ? null : MapToResponse(employee);
    }

    public async Task<EmployeeResponseDto> CreateAsync(
        EmployeeRequestDto request)
    {
        ValidateSkills(request.Skills);

        var employee = new Employee
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Department = request.Department.Trim(),
            Skills = request.Skills
                .Select(skill => new EmployeeSkill
                {
                    SkillName = skill.Trim()
                })
                .ToList()
        };

        await _repository.AddAsync(employee);
        await _repository.SaveChangesAsync();

        return MapToResponse(employee);
    }

    public async Task<EmployeeResponseDto?> UpdateAsync(
        int id,
        EmployeeRequestDto request)
    {
        ValidateSkills(request.Skills);

        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return null;

        employee.Name = request.Name.Trim();
        employee.Email = request.Email.Trim();
        employee.Department = request.Department.Trim();

        // Replace existing skills with the new skills
        employee.Skills.Clear();

        foreach (var skill in request.Skills)
        {
            employee.Skills.Add(new EmployeeSkill
            {
                SkillName = skill.Trim()
            });
        }

        await _repository.SaveChangesAsync();

        return MapToResponse(employee);
    }

    private static void ValidateSkills(List<string> skills)
    {
        if (skills == null ||
            skills.Count < 3 ||
            skills.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException(
                "An employee must have at least 3 valid skills.");
        }
    }

    private static EmployeeResponseDto MapToResponse(Employee employee)
    {
        return new EmployeeResponseDto
        {
            EmployeeId = employee.EmployeeId,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            Skills = employee.Skills
                .Select(s => s.SkillName)
                .ToList()
        };
    }


    public async Task<bool> PatchAsync(int id, EmployeePatchDto dto)
    {
        var employee = await _repository.GetByIdAsync(id);

        if (employee == null)
            return false;

        if (dto.Email != null)
        {
            var emailExists = await _repository.EmailExistsAsync(
                dto.Email, id);

            if (emailExists)
                throw new ArgumentException("Email already exists.");

            employee.Email = dto.Email;
        }

        if (dto.Name != null)
            employee.Name = dto.Name;

        if (dto.Department != null)
            employee.Department = dto.Department;

        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

}
