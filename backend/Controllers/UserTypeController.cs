using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
}
