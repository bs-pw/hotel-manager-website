using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Hotel
{
	[Column("hotel_id")]
	public int Id { get; set; }

	[Column("name")]
    public string Name { get; set; } = null!;
		
	[Column("check_in_time")]
    public TimeOnly CheckInTime { get; set; }

	[Column("check_out_time")]
	public TimeOnly CheckOutTime { get; set; }
}
