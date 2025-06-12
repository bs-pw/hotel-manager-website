using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomReservationController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomReservationController(AppDbContext context)
    {
        _context = context;
    }
//TODO delete or use
    // [HttpGet("by-room/{roomId}/{roomTypeId}")]
    // public async Task<ActionResult<IEnumerable<RoomReservationDatesDto>>> GetRoomReservationDates(string roomId, int roomTypeId)
    // {
    //     var reservations = await _context.room_reservation
    //         .Where(rr => rr.RoomId == roomId && rr.RoomTypeId == roomTypeId)
    //         .Include(rr => rr.Reservation)
    //         .Select(rr => new RoomReservationDatesDto
    //         {
    //             StartDate = rr.Reservation != null ? rr.Reservation.StartDate : DateOnly.MinValue,
    //             EndDate = rr.Reservation != null ? rr.Reservation.EndDate : DateOnly.MinValue
    //         })
    //         .ToListAsync();

    //     return Ok(reservations);
    // }
}