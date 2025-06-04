using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class RoomFacility
{
    [Column("room_facility_id")]
    public int Id { get; set; }

    [Column("facility_type_facility_id")]
    public int FacilityTypeId { get; set; }

    [ForeignKey("FacilityTypeId")]
    public FacilityType FacilityType { get; set; } = null!;

    [Column("room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [ForeignKey("RoomTypeId")]
    public RoomType RoomType { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }
}

public class CreateRoomFacilityDto
{
    public int FacilityTypeId { get; set; }
    public int RoomTypeId { get; set; }
    public int Quantity { get; set; }
}
