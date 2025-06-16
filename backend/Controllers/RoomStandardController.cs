using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomStandardController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomStandardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomStandard>>> GetRoomStandards()
    {
        return await _context.room_standard.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomStandard>> GetRoomStandard(int id)
    {
        var roomStandard = await _context.room_standard
            .FirstOrDefaultAsync(u => u.Id == id);

        if (roomStandard == null)
        {
            return NotFound();
        }

        return Ok(roomStandard);
    }

    [HttpPost]
    public async Task<ActionResult<RoomStandard>> CreateRoomStandard(CreateRoomStandardDto dto)
    {
        RoomStandard roomStandard = new()
        {
            Name = dto.Name,
            Description = dto.Description,
        };

        _context.room_standard.Add(roomStandard);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRoomStandards), new { id = roomStandard.Id }, roomStandard);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomStandard(int id)
    {
        var roomStandard = await _context.room_standard.FindAsync(id);
        if (roomStandard == null)
        {
            return NotFound();
        }

        _context.room_standard.Remove(roomStandard);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoomStandard(int id, CreateRoomStandardDto dto)
    {
        var roomStandard = await _context.room_standard.FindAsync(id);
        if (roomStandard == null)
        {
            return NotFound();
        }
        
        roomStandard.Name = dto.Name;
        roomStandard.Description = dto.Description;

        _context.room_standard.Update(roomStandard);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
