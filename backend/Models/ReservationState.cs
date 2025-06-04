using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;
public class ReservationState
{
    [Key]
    [Column("state_id")]
    public int StateId { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;
}

public class CreateReservationStateDto
{
    public string Name { get; set; } = null!;
}
