using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class ClientAnalytics
{

    [Column("client_client_id")]
    public int ClientId { get; set; }

    [Column("year")]
    public int Year { get; set; }

    [Column("month")]
    public int Month { get; set; }

    [Column("preferred_room")]
    public int PreferredRoomTypeId { get; set; }

    [Column("total_bookings_count")]
    public int TotalBookingsCount { get; set; }

    [ForeignKey("PreferredRoomTypeId")]
    public virtual RoomType? PreferredRoomType { get; set; }
    
    [ForeignKey("ClientId")]
    public virtual Client? Client { get; set; }
}
