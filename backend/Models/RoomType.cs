using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class RoomType
{
    [Column("room_type_id")]
    public int Id { get; set; }

    [Column("hotel_hotel_id")]
    public int HotelId { get; set; }

    [ForeignKey("HotelId")]
    public Hotel Hotel { get; set; } = null!;

    [Column("capacity")]
    public int Capacity { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("room_standard_standard_id")]
    public int RoomStandardId { get; set; }

    [ForeignKey("RoomStandardId")]
    public RoomStandard RoomStandard { get; set; } = null!;
}

public class CreateRoomTypeDto
{
    public int HotelId { get; set; }
    public int Capacity { get; set; }
    public string Name { get; set; } = null!;
    public int RoomStandardId { get; set; }
}
