using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserTypeController> _logger;

    public UserTypeController(AppDbContext context, ILogger<UserTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserType>>> GetUserTypes()
    {
        _logger.LogInformation("Getting all User Types");
        return await _context.user_type.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<UserType>> GetUserType(int id)
    {
        var userType = await _context.user_type
            .FirstOrDefaultAsync(u => u.Id == id);

        if (userType == null)
        {
            return NotFound();
        }

        return Ok(userType);
    }

    [HttpPost]
    public async Task<ActionResult<UserType>> CreateUserType(CreateUserTypeDto dto)
    {
        UserType userType = new()
        {
            Name = dto.Name,
        };

        _context.user_type.Add(userType);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserTypes), new { id = userType.Id }, userType);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUserTypes(int id)
    {
        var userType = await _context.user_type.FindAsync(id);
        if (userType == null)
        {
            return NotFound();
        }

        _context.user_type.Remove(userType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUserType(int id, CreateUserTypeDto dto)
    {
        var userType = await _context.user_type.FindAsync(id);
        if (userType == null)
        {
            return NotFound();
        }
        
        userType.Name = dto.Name;

        _context.user_type.Update(userType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
