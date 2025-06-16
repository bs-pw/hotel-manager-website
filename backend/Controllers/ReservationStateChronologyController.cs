using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationStateChronologyController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReservationStateChronologyController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationStateChronology>>> GetReservationStateChronologies()
    {
        return await _context.reservation_state_chronology
            .Include(r => r.Reservation)
            .Include(r => r.ReservationState)
            .ToListAsync();
    }

    [HttpGet("{chronologyId}")]
    public async Task<ActionResult<ReservationStateChronology>> GetReservationStateChronology(long chronologyId)
    {
        var chronology = await _context.reservation_state_chronology
            .Include(r => r.Reservation)
            .Include(r => r.ReservationState)
            .FirstOrDefaultAsync(r => r.ChronologyId == chronologyId);

        if (chronology == null)
            return NotFound();

        return Ok(chronology);
    }

    [HttpPost]
    public async Task<ActionResult<ReservationStateChronology>> CreateReservationStateChronology(CreateReservationStateChronologyDto dto)
    {
        var chronology = new ReservationStateChronology
        {
            ReservationReservationId = dto.ReservationReservationId,
            ReservationStateStateId = dto.ReservationStateStateId,
            Date = dto.Date
        };

        _context.reservation_state_chronology.Add(chronology);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservationStateChronology), new { chronologyId = chronology.ChronologyId }, chronology);
    }

    [HttpPut("{chronologyId}")]
    public async Task<IActionResult> UpdateReservationStateChronology(long chronologyId, CreateReservationStateChronologyDto dto)
    {
        var chronology = await _context.reservation_state_chronology
            .FirstOrDefaultAsync(r => r.ChronologyId == chronologyId);

        if (chronology == null)
            return NotFound();

        chronology.ReservationReservationId = dto.ReservationReservationId;
        chronology.ReservationStateStateId = dto.ReservationStateStateId;
        chronology.Date = dto.Date;

        _context.reservation_state_chronology.Update(chronology);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{chronologyId}")]
    public async Task<IActionResult> DeleteReservationStateChronology(long chronologyId)
    {
        var chronology = await _context.reservation_state_chronology
            .FirstOrDefaultAsync(r => r.ChronologyId == chronologyId);

        if (chronology == null)
            return NotFound();

        _context.reservation_state_chronology.Remove(chronology);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
