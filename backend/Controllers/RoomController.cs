using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
    {
        return await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomStatus)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .ToListAsync();
    }
    
    [HttpGet("{id}/{roomTypeId}")]
    public async Task<ActionResult<Room>> GetRoom(string id, int roomTypeId)
    {
        var room = await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .FirstOrDefaultAsync(u => u.Id == id && u.RoomTypeId == roomTypeId);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpGet("by-hotel/{hotelId}")]
    public async Task<ActionResult<IEnumerable<Room>>> GetRoomsByHotel(string hotelId)
    {
        if (!int.TryParse(hotelId, out int hotelIdInt))
        {
            return BadRequest("Invalid hotelId");
        }

        var rooms = await _context.room
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Where(r => r.RoomType.HotelId == hotelIdInt)
            .ToListAsync();

        if (rooms == null || !rooms.Any())
        {
            return NotFound();
        }

        return Ok(rooms);
    }

    [HttpPost]
    public async Task<ActionResult<Room>> CreateRoom(CreateRoomDto dto)
    {
        Room room = new()
        {
            Id = dto.Id,
            RoomStatusId = dto.RoomStatusId,
            RoomTypeId = dto.RoomTypeId,
            FloorNumber = dto.FloorNumber,
        };

        _context.room.Add(room);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRooms), new { id = room.Id }, room);
    }

    [HttpDelete("{id}/{roomTypeId}")]
    public async Task<IActionResult> DeleteRoom(string id, int roomTypeId)
    {
        var room = await _context.room.FirstOrDefaultAsync(r => r.Id == id && r.RoomTypeId == roomTypeId);
        if (room == null)
        {
            return NotFound();
        }

        _context.room.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}/{roomTypeId}")]
    public async Task<IActionResult> UpdateRoom(string id, int roomTypeId, CreateRoomDto dto)
    {
        var room = await _context.room.FirstOrDefaultAsync(r => r.Id == id && r.RoomTypeId == roomTypeId);
        if (room == null)
        {
            return NotFound();
        }

        room.RoomStatusId = dto.RoomStatusId;
        room.FloorNumber = dto.FloorNumber;
        // room.RoomTypeId = dto.RoomTypeId; // nie zmieniaj klucza złożonego!

        _context.room.Update(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    public class RoomReservationDatesDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    [HttpGet("reservations/{id}/{roomTypeId}")]
    public async Task<ActionResult<IEnumerable<RoomReservationDatesDto>>> GetRoomReservationDates(string id, int roomTypeId)
    {
        // Raw SQL: pobierz reservation_reservation_id dla danego pokoju
        var reservationIds = await _context.Database
            .SqlQueryRaw<long>(
                @"SELECT reservation_reservation_id 
                  FROM room_reservation 
                  WHERE room_room_id = {0} AND room_room_type_room_type_id = {1}",
                id, roomTypeId)
            .ToListAsync();

        if (!reservationIds.Any())
            return Ok(new List<RoomReservationDatesDto>());

        // Pobierz daty z tabeli reservation
        var reservations = await _context.reservation
            .Where(r => reservationIds.Contains(r.Id))
            .Select(r => new RoomReservationDatesDto
            {
                StartDate = r.StartDate,
                EndDate = r.EndDate
            })
            .ToListAsync();

        return Ok(reservations);
    }
}
