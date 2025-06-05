using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomTypeController> _logger;

    public RoomTypeController(AppDbContext context, ILogger<RoomTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomTypes()
    {
        _logger.LogInformation("Getting all Room Types");
        return await _context.room_type
            .Include(a => a.Hotel)
            .Include(a => a.RoomStandard)
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomType>> GetRoomType(int id)
    {
        var roomType = await _context.room_type
            .Include(a => a.Hotel)
            .Include(a => a.RoomStandard)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (roomType == null)
        {
            return NotFound();
        }

        return Ok(roomType);
    }

    [HttpPost]
    public async Task<ActionResult<RoomType>> CreateRoomType(CreateRoomTypeDto dto)
    {
        RoomType roomType = new()
        {
            HotelId = dto.HotelId,
            Capacity = dto.Capacity,
            Name = dto.Name,
            RoomStandardId = dto.RoomStandardId            
        };

        _context.room_type.Add(roomType);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRoomTypes), new { id = roomType.Id }, roomType);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomType(int id)
    {
        var roomType = await _context.room_type.FindAsync(id);
        if (roomType == null)
        {
            return NotFound();
        }

        _context.room_type.Remove(roomType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoomType(int id, CreateRoomTypeDto dto)
    {
        var roomType = await _context.room_type.FindAsync(id);
        if (roomType == null)
        {
            return NotFound();
        }
        
        roomType.HotelId = dto.HotelId;
        roomType.Capacity = dto.Capacity;
        roomType.Name = dto.Name;
        roomType.RoomStandardId = dto.RoomStandardId;

        _context.room_type.Update(roomType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
