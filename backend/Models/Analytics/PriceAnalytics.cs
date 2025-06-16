using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class PriceAnalytics
{
    [Column("year")]
    public int Year { get; set; }

    [Column("month")]
    public int Month { get; set; }

    [Column("room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [Column("min_price", TypeName = "numeric(8,2)")]
    public decimal MinPrice { get; set; }

    [Column("max_price", TypeName = "numeric(8,2)")]
    public decimal MaxPrice { get; set; }

    [ForeignKey("RoomTypeId")]
    public virtual RoomType? RoomType { get; set; }
}
