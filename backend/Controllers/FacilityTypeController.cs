using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FacilityTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<FacilityTypeController> _logger;

    public FacilityTypeController(AppDbContext context, ILogger<FacilityTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FacilityType>>> GetFacilityTypes()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.facility_type.ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
