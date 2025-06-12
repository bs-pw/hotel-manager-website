using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("room_reservation")]
public class RoomReservation
{
    [Column("reservation_reservation_id")]
    public long ReservationId { get; set; }

    [Column("room_room_id")]
    public string RoomId { get; set; } = null!;

    [Column("room_room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [ForeignKey("ReservationId")]
    public Reservation? Reservation { get; set; }

    [ForeignKey("RoomId,RoomTypeId")]
    public Room? Room { get; set; }
}

public class RoomReservationDatesDto
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}