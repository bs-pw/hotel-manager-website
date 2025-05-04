using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Reservation
{
    [Column("reservation_id")]
    public int Id { get; set; }

    [Column("client_client_id")]
    public int ClientId { get; set; }

    //TODO implement when client is implemented
    // [ForeignKey("ClientId")]
    // public Client Client { get; set; } = null!;

    [Column("start_date")]
    public DateTime StartDate { get; set; }

    [Column("end_date")]
    public DateTime EndDate { get; set; }

    [Column("number_of_guests")]
    public int NumberOfGuests { get; set; }
}
