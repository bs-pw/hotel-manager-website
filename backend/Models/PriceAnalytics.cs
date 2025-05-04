// using System.ComponentModel.DataAnnotations.Schema;
// using backend.Models.Common;
// namespace backend.Models;

// public class PriceAnalytics
// {
//     [Column("year")]
//     public int Year { get; set; }

//     [Column("month")]
//     public int Month { get; set; }

//     [Column("room_type_room_type_id")]
//     public int RoomTypeId { get; set; }

//     //TODO
//     // [ForeignKey("RoomTypeId")]
//     // public RoomType RoomType { get; set; } = null!;

//     [Column("date_period")]
//     public DateTime DatePeriod { get; set; }

//     [Column("avg_price", TypeName = "numeric(8,2)")]
//     public decimal AvgPrice { get; set; }

//     [Column("min_price", TypeName = "numeric(8,2)")]
//     public decimal MinPrice { get; set; }

//     [Column("max_price", TypeName = "numeric(8,2)")]
//     public decimal MaxPrice { get; set; }
// }
