using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;
public class RoomStatus
{
    [Key]
    [Column("status_id")]
    public int StatusId { get; set; }

    [Column("status_name")]
    public string StatusName { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; }
}