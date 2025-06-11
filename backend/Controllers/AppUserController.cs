using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppUserController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AppUserController> _logger;

    public AppUserController(AppDbContext context, ILogger<AppUserController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // [Authorize(Roles = "admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoPasswordAppUserDto>>> GetAppUsers()
    {
        _logger.LogInformation("Getting all App Users");
        var users = await _context.app_user
            .Include(u => u.Employee)
            .Include(u => u.Client)
            .Include(u => u.UserType)
            .ToListAsync();

        return Ok(users.Select(MapToNoPasswordAppUserDto));
    }

    // [Authorize(Roles = "admin")]
    [HttpGet("{id}")]
    public async Task<ActionResult<NoPasswordAppUserDto>> GetAppUser(int id)
    {
        var user = await _context.app_user
            .Include(u => u.Employee)
            .Include(u => u.Client)
            .Include(u => u.UserType)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(MapToNoPasswordAppUserDto(user));
    }

    // [Authorize(Roles = "admin")]
    [HttpGet("by-employee/{employeeId}")]
    public async Task<ActionResult<NoPasswordAppUserDto>> GetAppUserByEmployee(int employeeId)
    {
        var user = await _context.app_user
            .Where(u => u.EmployeeId == employeeId)
            .Include(u => u.Employee)
            // .Include(u => u.Client)
            .Include(u => u.UserType)
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound();
        }

        return Ok(MapToNoPasswordAppUserDto(user));
    }

    // [Authorize(Roles = "admin")]
    [HttpGet("by-client/{clientId}")]
    public async Task<ActionResult<IEnumerable<NoPasswordAppUserDto>>> GetAppUsersByClient(int clientId)
    {
        var users = await _context.app_user
            .Where(u => u.ClientId == clientId)
            // .Include(u => u.Employee)
            .Include(u => u.Client)
            .Include(u => u.UserType)
            .ToListAsync();

        if (users == null || !users.Any())
        {
            return NotFound();
        }

        return Ok(users.Select(MapToNoPasswordAppUserDto));
    }

    [HttpPost]
    public async Task<ActionResult<AppUser>> CreateAppUser(CreateAppUserDto dto)
    {
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        AppUser user = new AppUser
        {
            UsernameMail = dto.UsernameMail,
            PasswordHash = hashedPassword,
            EmployeeId = dto.EmployeeId,
            ClientId = dto.ClientId,
            UserTypeId = dto.UserTypeId
        };

        _context.app_user.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAppUsers), new { id = user.Id }, user);
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAppUser(long id, UpdateAppUserDto dto)
    {
        var user = await _context.app_user.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (dto.UsernameMail != null)
        {
            user.UsernameMail = dto.UsernameMail;
        }
        if (dto.Password != null)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }
        if (dto.EmployeeId.HasValue)
        {
            user.EmployeeId = dto.EmployeeId.Value;
        }
        if (dto.ClientId.HasValue)
        {
            user.ClientId = dto.ClientId.Value;
        }
        if (dto.UserTypeId.HasValue)
        {
            user.UserTypeId = dto.UserTypeId.Value;
        }


        _context.Entry(user).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.app_user.Any(u => u.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAppUser(long id)
    {
        var user = await _context.app_user.FindAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        _context.app_user.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password/{id}")]
    public async Task<IActionResult> ChangePassword(long id, ChangePasswordDto dto)
    {
        var user = await _context.app_user.FindAsync(id);
        if (user == null)
        {
            return NotFound("User not found.");
        }

        var currentUsername = User.Identity?.Name;
        var isAdmin = User.IsInRole("admin");

        if (!isAdmin && user.UsernameMail != currentUsername)
        {
            return Forbid("You are not allowed to change this password.");
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash))
        {
            return BadRequest("Old password is incorrect.");
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        _context.Entry(user).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return Ok("Password changed successfully.");
    }

    private NoPasswordAppUserDto MapToNoPasswordAppUserDto(AppUser user)
    {
        return new NoPasswordAppUserDto
        {
            Id = user.Id,
            UsernameMail = user.UsernameMail,
            EmployeeId = user.EmployeeId,
            ClientId = user.ClientId,
            UserTypeId = user.UserTypeId,
            Employee = user.Employee,
            Client = user.Client,
            UserType = user.UserType
        };
    }
}
