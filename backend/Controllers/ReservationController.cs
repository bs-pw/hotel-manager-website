using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReservationController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations()
    {
        return await _context.reservation
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetReservation(long id)
    {
        var reservation = await _context.reservation
            .FirstOrDefaultAsync(u => u.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpGet("by-client/{clientId}")]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservationsByClient(long clientId)
    {
        // TODO: check is client asking for their own reservations from JWT token or is admin / employee

        var reservations = await _context.reservation
            .Where(r => r.ClientId == clientId)
            .ToListAsync();

        if (reservations == null || !reservations.Any())
        {
            return NotFound();
        }

        return Ok(reservations);
    }

    [HttpPost]
    public async Task<ActionResult<Reservation>> CreateReservation(CreateReservationDto dto)
    {   
        var availableRoom = await _context.room
            .Where(r => r.RoomTypeId == dto.RoomTypeId)
            .Where(r => !_context.room_reservation
            .Any(rr =>
                rr.RoomId == r.Id &&
                rr.RoomTypeId == r.RoomTypeId &&
                _context.reservation.Any(res =>
                res.Id == rr.ReservationId &&
                ((dto.StartDate < res.EndDate) && (dto.EndDate > res.StartDate))
                )
            )
            )
            .FirstOrDefaultAsync();

        if (availableRoom == null)
        {
            return BadRequest("No available room of the selected type for the given dates.");
        }
        Reservation reservation = new()
        {
            ClientId = dto.ClientId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            NumberOfGuests = dto.NumberOfGuests,
            TotalPrice = dto.TotalPrice
        };
        _context.reservation.Add(reservation);
        await _context.SaveChangesAsync();

        RoomReservation roomReservation = new()
        {
            RoomId = availableRoom.Id,
            ReservationId = reservation.Id,
            RoomTypeId = dto.RoomTypeId
        };
        _context.room_reservation.Add(roomReservation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservations), new { id = reservation.Id }, reservation);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReservation(long id)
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
    public async Task<IActionResult> UpdateReservation(long id, CreateReservationDto dto)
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
