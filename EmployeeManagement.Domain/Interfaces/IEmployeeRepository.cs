
using EmployeeManagement.Domain.Entities;

namespace EmployeeManagement.Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);

    Task SaveChangesAsync();

    Task<bool> DeleteAsync(int id);

    Task<bool> EmailExistsAsync(string email,int excludeId);  

}
