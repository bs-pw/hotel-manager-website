using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientAnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ClientAnalyticsController> _logger;

    public ClientAnalyticsController(AppDbContext context, ILogger<ClientAnalyticsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientAnalytics>>> GetClientAnalytics()
    {
        _logger.LogInformation("Getting Client Analytics");
        return await _context.client_analytics
            .Include(a => a.Client)
            .Include(a => a.PreferredRoomType)
            .ToListAsync();
    }
}