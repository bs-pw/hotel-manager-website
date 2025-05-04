using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExtrasTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExtrasTypeController> _logger;

    public ExtrasTypeController(AppDbContext context, ILogger<ExtrasTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExtrasType>>> GetAmenityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.extras_type
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
