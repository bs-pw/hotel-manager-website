using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class GuestHistory
{
    [Key]
    [Column("entry_id")]
    public long Id { get; set; }

    [Column("room_room_id")]
    public string RoomId { get; set; } = null!;

    [Column("person_client_id")]
    public int PersonClientId { get; set; }

    [Column("room_room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [Column("check_in_date")]
    public DateTime CheckInDate { get; set; }

    [Column("check_out_date")]
    public DateTime CheckOutDate { get; set; }

    [ForeignKey("PersonClientId")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("RoomTypeId")]
    public virtual RoomType RoomType { get; set; } = null!;
}

public class CreateGuestHistoryDto
{
    public string RoomId { get; set; } = null!;
    public int PersonClientId { get; set; }
    public int RoomTypeId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
}
