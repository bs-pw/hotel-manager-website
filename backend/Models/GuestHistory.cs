using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;
public class GuestHistory
{
    [Key]
    [Column("entry_id")]
    public long EntryId { get; set; }

    [Column("room_room_id")]
    public string RoomRoomId { get; set; } = null!;

    [Column("person_client_id")]
    public int PersonClientId { get; set; }

    [Column("room_room_type_room_type_id")]
    public int RoomRoomTypeRoomTypeId { get; set; }

    [Column("check_in_date")]
    public DateTime CheckInDate { get; set; }

    [Column("check_out_date")]
    public DateTime CheckOutDate { get; set; }

    [ForeignKey("PersonClientId")]
    public virtual Person Person { get; set; } = null!;

    [ForeignKey("RoomRoomId")]
    public virtual Room Room { get; set; } = null!;

    [ForeignKey("RoomRoomTypeRoomTypeId")]
    public virtual RoomType RoomType { get; set; } = null!;
}
