using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationController> _logger;

    public ReservationController(AppDbContext context, ILogger<ReservationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations()
    {
        _logger.LogInformation("Getting all Reservations Types");
        return await _context.reservation
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetReservation(int id)
    {
        var reservation = await _context.reservation
            .FirstOrDefaultAsync(u => u.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpPost]
    public async Task<ActionResult<Reservation>> CreateReservation(CreateReservationDto dto)
    {
        Reservation reservation = new()
        {
            ClientId = dto.ClientId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            NumberOfGuests = dto.NumberOfGuests,
        };

        _context.reservation.Add(reservation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservations), new { id = reservation.Id }, reservation);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservation(int id)
    {
        var reservation = await _context.reservation.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }

        _context.reservation.Remove(reservation);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReservation(int id, CreateReservationDto dto)
    {
        var reservation = await _context.reservation.FindAsync(id);
        if (reservation == null)
        {
            return NotFound();
        }
        
        reservation.ClientId = dto.ClientId;
        reservation.StartDate = dto.StartDate;
        reservation.EndDate = dto.EndDate;
        reservation.NumberOfGuests = dto.NumberOfGuests;

        _context.reservation.Update(reservation);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
