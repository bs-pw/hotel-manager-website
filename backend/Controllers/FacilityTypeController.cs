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
        _logger.LogInformation("Getting all Facility Types");
        return await _context.facility_type.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<FacilityType>> GetFacilityType(int id)
    {
        var facilityType = await _context.facility_type
            .FirstOrDefaultAsync(u => u.Id == id);

        if (facilityType == null)
        {
            return NotFound();
        }

        return Ok(facilityType);
    }

    [HttpPost]
    public async Task<ActionResult<FacilityType>> CreateFacilityType(CreateFacilityTypeDto dto)
    {
        FacilityType facilityType = new()
        {
            Name = dto.Name,
            Description = dto.Description,
        };

        _context.facility_type.Add(facilityType);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFacilityTypes), new { id = facilityType.Id }, facilityType);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFacilityType(int id)
    {
        var facilityType = await _context.facility_type.FindAsync(id);
        if (facilityType == null)
        {
            return NotFound();
        }

        _context.facility_type.Remove(facilityType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateFacilityType(int id, CreateFacilityTypeDto dto)
    {
        var facilityType = await _context.facility_type.FindAsync(id);
        if (facilityType == null)
        {
            return NotFound();
        }
        
        facilityType.Name = dto.Name;
        facilityType.Description = dto.Description;

        _context.facility_type.Update(facilityType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
