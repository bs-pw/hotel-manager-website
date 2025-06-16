using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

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

    [Column("reservation_reservation_id")]
    public long ReservationReservationId { get; set; }

    [ForeignKey("PaymentMethodMethodId")]
    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    [ForeignKey("ReservationReservationId")]
    public virtual Reservation Reservation { get; set; } = null!;
}

public class CreatePaymentDto
{
    public int PaymentMethodMethodId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public long ReservationReservationId { get; set; }
}