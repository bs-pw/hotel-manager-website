using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomController> _logger;

    public RoomController(AppDbContext context, ILogger<RoomController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
    {
        _logger.LogInformation("Getting all Rooms");
        return await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Room>> GetRoom(string id)
    {
        var room = await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpGet("byHotel/{hotelId}")]
    public async Task<ActionResult<IEnumerable<Room>>> GetRoomsByHotel(string hotelId)
    {
        if (!int.TryParse(hotelId, out int hotelIdInt))
        {
            return BadRequest("Invalid hotelId");
        }

        var rooms = await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .Where(r => r.RoomType.HotelId == hotelIdInt)
            .ToListAsync();

        if (rooms == null || !rooms.Any())
        {
            return NotFound();
        }

        return Ok(rooms);
    }

    [HttpPost]
    public async Task<ActionResult<Room>> CreateRoom(CreateRoomDto dto)
    {
        Room room = new()
        {
            Id = dto.Id,
            RoomStatusId = dto.RoomStatusId,
            RoomTypeId = dto.RoomTypeId,
            FloorNumber = dto.FloorNumber,
        };

        _context.room.Add(room);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, room);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(string id)
    {
        var room = await _context.room.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        _context.room.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, CreateRoomDto dto)
    {
        var room = await _context.room.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }
        
        room.Id = dto.Id;
        room.RoomStatusId = dto.RoomStatusId;
        room.RoomTypeId = dto.RoomTypeId;
        room.FloorNumber = dto.FloorNumber;

        _context.room.Update(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
