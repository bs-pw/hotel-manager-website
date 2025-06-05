using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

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
    
    [HttpGet("{id}")]
    public async Task<ActionResult<AmenityInHotel>> GetAmenityInHotel(int id)
    {
        var amenity = await _context.amenity_in_hotel
            .Include(a => a.Hotel)
            .Include(a => a.Type)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (amenity == null)
        {
            return NotFound();
        }

        return Ok(amenity);
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<AmenityInHotel>> CreateAmenityInHotel(CreateAmenityInHotelDto dto)
    {
        AmenityInHotel amenity = new AmenityInHotel
        {
            HotelId = dto.HotelId,
            AmenityTypeId = dto.AmenityTypeId,
            Location = dto.Location
        };

        _context.amenity_in_hotel.Add(amenity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAmenitiesInHotel), new { id = amenity.Id }, amenity);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAmenityInHotel(int id)
    {
        var amenity = await _context.amenity_in_hotel.FindAsync(id);
        if (amenity == null)
        {
            return NotFound();
        }

        _context.amenity_in_hotel.Remove(amenity);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAmenityInHotel(int id, CreateAmenityInHotelDto dto)
    {
        var amenity = await _context.amenity_in_hotel.FindAsync(id);
        if (amenity == null)
        {
            return NotFound();
        }

        amenity.HotelId = dto.HotelId;
        amenity.AmenityTypeId = dto.AmenityTypeId;
        amenity.Location = dto.Location;

        _context.amenity_in_hotel.Update(amenity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
