
using EmployeeManagement.Business.Interfaces;
using EmployeeManagement.Business.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(
        this IServiceCollection services)
    {
        services.AddScoped<IEmployeeService, EmployeeService>();

        return services;
    }
}
