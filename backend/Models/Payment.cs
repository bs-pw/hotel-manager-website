using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;
public class Payment
{
    [Key]
    [Column("payment_id")]
    public long PaymentId { get; set; }

    [Column("payment_method_method_id")]
    public int PaymentMethodMethodId { get; set; }

    [Column("amount")]
    public decimal Amount { get; set; }

    [Column("payment_date")]
    public DateTime PaymentDate { get; set; }

    [Column("reservation_state_chronology_chronology_id")]
    public long ReservationStateChronologyChronologyId { get; set; }

    [Column("reservation_state_chronology_reservation_reservation_id")]
    public long ReservationStateChronologyReservationReservationId { get; set; }

    [ForeignKey("PaymentMethodMethodId")]
    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    [ForeignKey(nameof(ReservationStateChronologyChronologyId) + "," + nameof(ReservationStateChronologyReservationReservationId))]
    public virtual ReservationStateChronology ReservationStateChronology { get; set; } = null!;
}

public class CreatePaymentDto
{
    public int PaymentMethodMethodId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public long ReservationStateChronologyChronologyId { get; set; }
    public long ReservationStateChronologyReservationReservationId { get; set; }
}