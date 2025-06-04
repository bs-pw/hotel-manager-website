using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class RoomStandard
{
    [Column("standard_id")]
    public int Id { get; set; }

    [Column("standard_name")]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;
}

public class CreateRoomStandardDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
}
