using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomTypeController> _logger;

    public RoomTypeController(AppDbContext context, ILogger<RoomTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomType>>> GetAmenityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.room_type
            .Include(a => a.Hotel)
            .Include(a => a.RoomStandard)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
