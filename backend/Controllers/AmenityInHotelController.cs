using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmenityInHotelController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AmenityInHotelController> _logger;

    public AmenityInHotelController(AppDbContext context, ILogger<AmenityInHotelController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmenityInHotel>>> GetAmenitiesInHotel()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.amenity_in_hotel
            .Include(a => a.Hotel)
            .Include(a => a.Type)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
