using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomStatusController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomStatusController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomStatus>>> GetRoomStatuses()
    {
        return await _context.room_status.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomStatus>> GetRoomStatus(int id)
    {
        var roomStatus = await _context.room_status
            .FirstOrDefaultAsync(u => u.StatusId == id);

        if (roomStatus == null)
        {
            return NotFound();
        }

        return Ok(roomStatus);
    }

    [HttpPost]
    public async Task<ActionResult<RoomStatus>> CreateRoomStatus(CreateRoomStatusDto dto)
    {
        RoomStatus roomStatus = new()
        {
            StatusName = dto.StatusName,
            Description = dto.Description
        };

        _context.room_status.Add(roomStatus);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRoomStatuses), new { id = roomStatus.StatusId }, roomStatus);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomStatus(int id)
    {
        var roomStatus = await _context.room_status.FindAsync(id);
        if (roomStatus == null)
        {
            return NotFound();
        }

        _context.room_status.Remove(roomStatus);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoomStatus(int id, CreateRoomStatusDto dto)
    {
        var roomStatus = await _context.room_status.FindAsync(id);
        if (roomStatus == null)
        {
            return NotFound();
        }
        
        roomStatus.StatusName = dto.StatusName;
        roomStatus.Description = dto.Description;

        _context.room_status.Update(roomStatus);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
