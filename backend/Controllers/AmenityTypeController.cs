using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmenityTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AmenityTypeController> _logger;

    public AmenityTypeController(AppDbContext context, ILogger<AmenityTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmenityType>>> GetAmenityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.amenity_type.ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
