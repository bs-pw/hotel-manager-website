using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class HotelController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<HotelController> _logger;

    public HotelController(AppDbContext context, ILogger<HotelController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHotels()
    {
        _logger.LogInformation("Getting all Hotels");
        return await _context.hotel.ToListAsync(); 
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Hotel>> GetHotel(int id)
    {
        var hotel = await _context.hotel
            .FirstOrDefaultAsync(u => u.Id == id);

        if (hotel == null)
        {
            return NotFound();
        }

        return Ok(hotel);
    }

    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<ActionResult<Hotel>> CreateHotel(CreateHotelDto dto)
    {
        Hotel hotel = new()
        {
            Name = dto.Name,
            Category = dto.Category,
            Country = dto.Country,
            Address = dto.Address,
            PostalCode = dto.PostalCode,
            CheckInTime = dto.CheckInTime,
            CheckOutTime = dto.CheckOutTime,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Description = dto.Description
        };

        _context.hotel.Add(hotel);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHotels), new { id = hotel.Id }, hotel);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {
        var hotel = await _context.hotel.FindAsync(id);
        if (hotel == null)
        {
            return NotFound();
        }

        _context.hotel.Remove(hotel);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHotel(int id, CreateHotelDto dto)
    {
        var hotel = await _context.hotel.FindAsync(id);
        if (hotel == null)
        {
            return NotFound();
        }
        
        hotel.Name = dto.Name;
        hotel.Category = dto.Category;
        hotel.Country = dto.Country;
        hotel.Address = dto.Address;
        hotel.PostalCode = dto.PostalCode;
        hotel.CheckInTime = dto.CheckInTime;
        hotel.CheckOutTime = dto.CheckOutTime;
        hotel.PhoneNumber = dto.PhoneNumber;
        hotel.Email = dto.Email;
        hotel.Description = dto.Description;

        _context.hotel.Update(hotel);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
