using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestHistoryController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<GuestHistoryController> _logger;

    public GuestHistoryController(AppDbContext context, ILogger<GuestHistoryController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GuestHistory>>> GetGuestHistories()
    {
        _logger.LogInformation("Getting all Guest History entries");
        return await _context.guest_history
            .Include(g => g.Client)
            .Include(g => g.RoomType)
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<GuestHistory>> GetGuestHistory(int id)
    {
        var guestHistory = await _context.guest_history
            .Include(g => g.Client)
            .Include(g => g.RoomType)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (guestHistory == null)
        {
            return NotFound();
        }

        return Ok(guestHistory);
    }

    [HttpPost]
    public async Task<ActionResult<GuestHistory>> CreateGuestHistory(CreateGuestHistoryDto dto)
    {
        GuestHistory guestHistory = new()
        {
            RoomId = dto.RoomId,
            PersonClientId = dto.PersonClientId,
            RoomTypeId = dto.RoomTypeId,
            CheckInDate = dto.CheckInDate,
            CheckOutDate = dto.CheckOutDate
        };

        _context.guest_history.Add(guestHistory);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGuestHistories), new { id = guestHistory.Id }, guestHistory);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGuestHistory(int id)
    {
        var guestHistory = await _context.guest_history.FindAsync(id);
        if (guestHistory == null)
        {
            return NotFound();
        }

        _context.guest_history.Remove(guestHistory);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGuestHistory(int id, CreateGuestHistoryDto dto)
    {
        var guestHistory = await _context.guest_history.FindAsync(id);
        if (guestHistory == null)
        {
            return NotFound();
        }
        
        guestHistory.RoomId = dto.RoomId;
        guestHistory.PersonClientId = dto.PersonClientId;
        guestHistory.RoomTypeId = dto.RoomTypeId;
        guestHistory.CheckInDate = dto.CheckInDate;
        guestHistory.CheckOutDate = dto.CheckOutDate;

        _context.guest_history.Update(guestHistory);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
