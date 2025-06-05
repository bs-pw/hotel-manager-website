using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsExtraController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationsExtraController> _logger;

    public ReservationsExtraController(AppDbContext context, ILogger<ReservationsExtraController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationsExtra>>> GetReservationExtras()
    {
        _logger.LogInformation("Getting all Reservations Extras");
        return await _context.reservations_extra
            .Include(r => r.ExtrasType)
            .Include(r => r.Reservation)
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationsExtra>> GetReservationsExtra(int id)
    {
        var reservationExtra = await _context.reservations_extra
            .Include(r => r.ExtrasType)
            .Include(r => r.Reservation)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (reservationExtra == null)
        {
            return NotFound();
        }

        return Ok(reservationExtra);
    }

    [HttpPost]
    public async Task<ActionResult<ReservationsExtra>> CreateReservationsExtra(CreateReservationsExtraDto dto)
    {
        ReservationsExtra reservationsExtra = new()
        {
            ReservationId = dto.ReservationId,
            ExtrasTypeId = dto.ExtrasTypeId,
            Amount = dto.Amount,
        };

        _context.reservations_extra.Add(reservationsExtra);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservationExtras), new { id = reservationsExtra.Id }, reservationsExtra);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservationsExtra(int id)
    {
        var reservationsExtra = await _context.reservations_extra.FindAsync(id);
        if (reservationsExtra == null)
        {
            return NotFound();
        }

        _context.reservations_extra.Remove(reservationsExtra);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReservationExtra(int id, CreateReservationsExtraDto dto)
    {
        var reservationExtra = await _context.reservations_extra.FindAsync(id);
        if (reservationExtra == null)
        {
            return NotFound();
        }
        
        reservationExtra.ReservationId = dto.ReservationId;
        reservationExtra.ExtrasTypeId = dto.ExtrasTypeId;
        reservationExtra.Amount = dto.Amount;

        _context.reservations_extra.Update(reservationExtra);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
