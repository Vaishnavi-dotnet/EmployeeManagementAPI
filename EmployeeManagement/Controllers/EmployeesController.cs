
using EmployeeManagement.Business.DTOs;
using EmployeeManagement.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // GET: api/employees
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _employeeService.GetAllAsync();

        return Ok(employees);
    }

    // POST: api/employees
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] EmployeeRequestDto request)
    {
        try
        {
            var employee = await _employeeService.CreateAsync(request);

            return StatusCode(201, employee);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "An employee with this email may already exist."
            });
        }
    }

    // GET by ID - internal helper for CreatedAtAction
    // This is NOT exposed as an additional API endpoint.
    private async Task<IActionResult> GetById(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    // PUT: api/employees/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] EmployeeRequestDto request)
    {
        try
        {
            var employee = await _employeeService.UpdateAsync(id, request);

            if (employee == null)
                return NotFound(new
                {
                    message = $"Employee with ID {id} not found."
                });

            return Ok(employee);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "An employee with this email may already exist."
            });
        }
    }


    // PATCH: api/employees/{id}
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(
        int id,
        [FromBody] EmployeePatchDto dto)
    {
        try
        {
            var updated = await _employeeService.PatchAsync(id, dto);

            if (!updated)
            {
                return NotFound(new
                {
                    message = $"Employee with ID {id} not found."
                });
            }

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "An employee with this email may already exist."
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _employeeService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = $"Employee with ID {id} not found."
            });
        }

        return NoContent();
    }

}
