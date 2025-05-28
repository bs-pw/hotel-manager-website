using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppUser>>> GetAppUsers()
    {
        _logger.LogInformation("Getting all App Users");
        return await _context.app_user
            .Include(u => u.Employee)
            .Include(u => u.Client)
            .Include(u => u.UserType)
            .ToListAsync();
    }
}
