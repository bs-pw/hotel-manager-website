using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Reservation
{
    [Column("reservation_id")]
    public long Id { get; set; }

    [Column("client_client_id")]
    public int ClientId { get; set; }

    [Column("total_price")]
    public decimal TotalPrice { get; set; }

    [ForeignKey("ClientId")]
    public Client Client { get; set; } = null!;

    [Column("start_date")]
    public DateTime StartDate { get; set; }

    [Column("end_date")]
    public DateTime EndDate { get; set; }

    [Column("number_of_guests")]
    public int NumberOfGuests { get; set; }
}

public class CreateReservationDto
{
    public int ClientId { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int NumberOfGuests { get; set; }
}
