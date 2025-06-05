using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class ReservationStateChronology
{
    [Column("chronology_id")]
    public long ChronologyId { get; set; }

    [Column("reservation_reservation_id")]
    public long ReservationReservationId { get; set; }

    [Column("date")]
    public DateTime Date { get; set; }

    [Column("reservation_state_state_id")]
    public int ReservationStateStateId { get; set; }

    [ForeignKey("ReservationReservationId")]
    public virtual Reservation Reservation { get; set; } = null!;

    [ForeignKey("ReservationStateStateId")]
    public virtual ReservationState ReservationState { get; set; } = null!;
}

public class CreateReservationStateChronologyDto
{
    public long ReservationReservationId { get; set; }
    public DateTime Date { get; set; }
    public int ReservationStateStateId { get; set; }
}