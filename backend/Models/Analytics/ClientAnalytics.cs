using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class ClientAnalytics
{

    [Column("client_client_id")]
    public int ClientClientId { get; set; }

    [Column("year")]
    public int Year { get; set; }

    [Column("month")]
    public int Month { get; set; }

    [Column("preferred_room")]
    public string PreferredRoom { get; set; } = null!;

    [Column("total_bookings_count")]
    public int TotalBookingsCount { get; set; }
    
    [ForeignKey("ClientClientId")]
    public virtual Client? Client { get; set; }
}
