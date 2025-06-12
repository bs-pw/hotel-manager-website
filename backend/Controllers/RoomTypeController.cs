using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypeController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomTypeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomTypes()
    {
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

    [HttpGet("availability/{startDate}/{endDate}")]
    public async Task<ActionResult<IEnumerable<RoomType>>> GetAvailableRoomTypes(DateOnly startDate, DateOnly endDate)
    {
        var availableRoomTypeIds = await _context.room
            .Where(room => !_context.room_reservation
                .Include(rr => rr.Reservation)
                .Any(rr =>
                    rr.RoomId == room.Id &&
                    rr.RoomTypeId == room.RoomTypeId &&
                    rr.Reservation != null &&
                    rr.Reservation.StartDate < endDate &&
                    rr.Reservation.EndDate > startDate
                )
            )
            .Select(r => r.RoomTypeId)
            .Distinct()
            .ToListAsync();

        var result = await _context.room_type
            .Include(rt => rt.Hotel)
            .Include(rt => rt.RoomStandard)
            .Where(rt => availableRoomTypeIds.Contains(rt.Id))
            .ToListAsync();

        return Ok(result);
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
