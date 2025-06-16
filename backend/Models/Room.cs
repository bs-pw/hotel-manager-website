using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Room
{
    [Column("room_id")]
    public required string Id { get; set; }

    [Column("room_status_status_id")]
    public int RoomStatusId { get; set; }

    [ForeignKey("RoomStatusId")]
    public RoomStatus RoomStatus { get; set; } = null!;

    [Column("room_type_room_type_id")]
    public required int RoomTypeId { get; set; }

    [ForeignKey("RoomTypeId")]
    public RoomType RoomType { get; set; } = null!;

    [Column("floor_number")]
    public int FloorNumber { get; set; }

    [Column("last_cleaned_date")]
    public DateTime LastCleanedDate { get; set; } = DateTime.Now;
}

public class CreateRoomDto
{
    public required string Id { get; set; }
    public int RoomStatusId { get; set; }
    public int RoomTypeId { get; set; }
    public int FloorNumber { get; set; }
}
