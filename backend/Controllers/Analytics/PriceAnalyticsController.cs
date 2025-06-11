using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceAnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<PriceAnalyticsController> _logger;

    public PriceAnalyticsController(AppDbContext context, ILogger<PriceAnalyticsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PriceAnalytics>>> GetPriceAnalytics()
    {
        _logger.LogInformation("Getting Price Analytics");
        return await _context.price_analytics
            .Include(a => a.RoomType)
            .Include(a => a.RoomType.Hotel)
            .Include(a => a.RoomType.RoomStandard)
            .ToListAsync();
    }
}
