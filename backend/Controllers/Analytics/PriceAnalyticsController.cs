using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceAnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PriceAnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PriceAnalytics>>> GetPriceAnalytics()
    {
        return await _context.price_analytics
            .Include(a => a.RoomType)
            .Include(a => a.RoomType != null ? a.RoomType.Hotel : null)
            .Include(a => a.RoomType != null ? a.RoomType.RoomStandard : null)
            .ToListAsync();
    }
}
