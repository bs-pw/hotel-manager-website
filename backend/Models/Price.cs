using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Price
{
    [Column("price_id")]
    public int Id { get; set; }

    [Column("room_type_room_type_id")]
    public int RoomTypeId { get; set; }

    [ForeignKey("RoomTypeId")]
    public RoomType RoomType { get; set; } = null!;

    [Column("price")]
    public decimal PriceValue { get; set; }

    [Column("valid_from")]
    public DateTime StartDate { get; set; }

    [Column("valid_to")]
    public DateTime? EndDate { get; set; }
}

public class CreatePriceDto
{
    public int RoomTypeId { get; set; }
    public decimal PriceValue { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
