using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(AppDbContext context, ILogger<EmployeeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
    {
        _logger.LogInformation("Getting all Employees");
        return await _context.employee.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Employee>> GetEmployee(int id)
    {
        var employee = await _context.employee
            .FirstOrDefaultAsync(u => u.Id == id);

        if (employee == null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<Employee>> CreateEmployee(CreateEmployeeDto dto)
    {
        Employee employee = new()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        _context.employee.Add(employee);
        await _context.SaveChangesAsync();

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var appUser = new AppUser
        {
            UsernameMail = dto.UsernameMail,
            PasswordHash = hashedPassword,
            EmployeeId = employee.Id,
            UserTypeId = 2 // Employee
        };

        _context.app_user.Add(appUser);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEmployees), new { id = employee.Id }, employee);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.employee.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        _context.employee.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.employee.FindAsync(id);
        if (employee == null)
        {
            return NotFound();
        }
        
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;

        _context.employee.Update(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
