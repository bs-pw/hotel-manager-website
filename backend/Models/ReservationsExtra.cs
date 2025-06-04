using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class ReservationsExtra
{
    [Column("extra_reservation_id")]
    public int Id { get; set; }

    [Column("reservation_reservation_id")]
    public long ReservationId { get; set; }

    [ForeignKey("ReservationId")]
    public Reservation Reservation { get; set; } = null!;

    [Column("extras_type_extras_type_id")]
    public int ExtrasTypeId { get; set; }

    [ForeignKey("ExtrasTypeId")]
    public ExtrasType ExtrasType { get; set; } = null!;

    [Column("amount")]
    public int Amount { get; set; }
}

public class CreateReservationsExtraDto
{
    public long ReservationId { get; set; }
    public int ExtrasTypeId { get; set; }
    public int Amount { get; set; }
}
