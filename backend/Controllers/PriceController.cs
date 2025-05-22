using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<PriceController> _logger;

    public PriceController(AppDbContext context, ILogger<PriceController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Price>>> GetAmenityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.price
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
