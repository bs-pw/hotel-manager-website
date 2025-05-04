using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Room
{
    [Column("room_id")]
    public string Id { get; set; } = null!;

    [Column("room_status_status_id")]
    public int RoomStatusId { get; set; }

    //TODO implement when we have RoomStatus class
    // [ForeignKey("RoomStatusId")]
    // public RoomStatus RoomStatus { get; set; } = null!;

    [Column("room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [ForeignKey("RoomTypeId")]
    public RoomType RoomType { get; set; } = null!;

    [Column("floor_number")]
    public int FloorNumber { get; set; }

    [Column("last_cleaned_date")]
    public DateTime LastCleanedDate { get; set; } = DateTime.Now;
}
