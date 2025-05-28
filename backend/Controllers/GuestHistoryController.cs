using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestHistoryController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<GuestHistoryController> _logger;

    public GuestHistoryController(AppDbContext context, ILogger<GuestHistoryController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestHistory>>> GetGuestHistories()
    {
        _logger.LogInformation("Getting all Guest History entries");
        return await _context.guest_history
            .Include(g => g.Client)
            .Include(g => g.RoomType)
            .ToListAsync();
    }
}
