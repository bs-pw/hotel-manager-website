using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationStateController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationStateController> _logger;

    public ReservationStateController(AppDbContext context, ILogger<ReservationStateController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationState>>> GetReservationStates()
    {
        _logger.LogInformation("Getting Reservation States");
        return await _context.reservation_state.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationState>> GetReservationState(int id)
    {
        var reservationState = await _context.reservation_state
            .FirstOrDefaultAsync(u => u.StateId == id);

        if (reservationState == null)
        {
            return NotFound();
        }

        return Ok(reservationState);
    }

    [HttpPost]
    public async Task<ActionResult<ReservationState>> CreateReservationState(CreateReservationStateDto dto)
    {
        ReservationState reservationState = new()
        {
            Name = dto.Name,
        };

        _context.reservation_state.Add(reservationState);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservationStates), new { id = reservationState.StateId }, reservationState);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservationState(int id)
    {
        var reservationState = await _context.reservation_state.FindAsync(id);
        if (reservationState == null)
        {
            return NotFound();
        }

        _context.reservation_state.Remove(reservationState);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReservationState(int id, CreateReservationStateDto dto)
    {
        var reservationState = await _context.reservation_state.FindAsync(id);
        if (reservationState == null)
        {
            return NotFound();
        }
        
        reservationState.Name = dto.Name;
        
        _context.reservation_state.Update(reservationState);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
