using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomController> _logger;

    public RoomController(AppDbContext context, ILogger<RoomController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetAmenityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
