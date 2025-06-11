using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmenityTypeController : ControllerBase
{
    private readonly AppDbContext _context;

    public AmenityTypeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AmenityType>>> GetAmenityTypes()
    {
        return await _context.amenity_type.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AmenityType>> GetAmenityType(int id)
    {
        var amenity = await _context.amenity_type
            .FirstOrDefaultAsync(u => u.Id == id);

        if (amenity == null)
        {
            return NotFound();
        }

        return Ok(amenity);
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<AmenityType>> CreateAmenityType(CreateAmenityTypeDto dto)
    {
        AmenityType amenity = new()
        {
            Name = dto.Name,
            Description = dto.Description,
        };

        _context.amenity_type.Add(amenity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAmenityTypes), new { id = amenity.Id }, amenity);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAmenityType(int id)
    {
        var amenity = await _context.amenity_type.FindAsync(id);
        if (amenity == null)
        {
            return NotFound();
        }

        _context.amenity_type.Remove(amenity);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAmenityType(int id, CreateAmenityTypeDto dto)
    {
        var amenity = await _context.amenity_type.FindAsync(id);
        if (amenity == null)
        {
            return NotFound();
        }

        amenity.Name = dto.Name;
        amenity.Description = dto.Description;

        _context.amenity_type.Update(amenity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
