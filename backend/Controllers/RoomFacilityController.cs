using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomFacilityController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<RoomFacilityController> _logger;

    public RoomFacilityController(AppDbContext context, ILogger<RoomFacilityController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomFacility>>> GetRoomFacilities()
    {
        _logger.LogInformation("Getting all Room Facilities Types");
        return await _context.room_facility
            .Include(a => a.FacilityType)
            .Include(a => a.RoomType)
            .Include(a => a.RoomType.Hotel)
            .Include(a => a.RoomType.RoomStandard)
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomFacility>> GetRoomFacility(int id)
    {
        var roomFacility = await _context.room_facility
            .FirstOrDefaultAsync(u => u.Id == id);

        if (roomFacility == null)
        {
            return NotFound();
        }

        return Ok(roomFacility);
    }

    [HttpPost]
    public async Task<ActionResult<RoomFacility>> CreateRoomFacility(CreateRoomFacilityDto dto)
    {
        RoomFacility roomFacility = new()
        {
            FacilityTypeId = dto.FacilityTypeId,
            RoomTypeId = dto.RoomTypeId,
            Quantity = dto.Quantity
        };

        _context.room_facility.Add(roomFacility);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRoomFacilities), new { id = roomFacility.Id }, roomFacility);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoomFacility(int id)
    {
        var roomFacility = await _context.room_facility.FindAsync(id);
        if (roomFacility == null)
        {
            return NotFound();
        }

        _context.room_facility.Remove(roomFacility);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoomFacility(int id, CreateRoomFacilityDto dto)
    {
        var roomFacility = await _context.room_facility.FindAsync(id);
        if (roomFacility == null)
        {
            return NotFound();
        }
        
        roomFacility.FacilityTypeId = dto.FacilityTypeId;
        roomFacility.RoomTypeId = dto.RoomTypeId;
        roomFacility.Quantity = dto.Quantity;

        _context.room_facility.Update(roomFacility);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
