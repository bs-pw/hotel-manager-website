using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomFacilityController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomFacilityController> _logger;

    public RoomFacilityController(AppDbContext context, ILogger<RoomFacilityController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomFacility>>> GetRoomFacilities()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.room_facility
            .Include(a => a.FacilityType)
            .Include(a => a.RoomType)
            .Include(a => a.RoomType.Hotel)
            .Include(a => a.RoomType.RoomStandard)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
