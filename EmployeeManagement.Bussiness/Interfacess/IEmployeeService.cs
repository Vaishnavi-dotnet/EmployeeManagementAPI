using EmployeeManagement.Business.DTOs;

namespace EmployeeManagement.Business.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeResponseDto>> GetAllAsync();

    Task<EmployeeResponseDto?> GetByIdAsync(int id);

    Task<EmployeeResponseDto> CreateAsync(EmployeeRequestDto request);

    Task<EmployeeResponseDto?> UpdateAsync(
        int id,
        EmployeeRequestDto request);

    Task<bool> PatchAsync(int id, EmployeePatchDto dto);


    Task<bool> DeleteAsync(int id);

}

