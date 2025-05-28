using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomStandardController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomStandardController> _logger;

    public RoomStandardController(AppDbContext context, ILogger<RoomStandardController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomStandard>>> GetRoomStandards()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.room_standard.ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
