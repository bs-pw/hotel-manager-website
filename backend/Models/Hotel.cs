using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;

namespace backend.Models;

public class Hotel : Basic
{
	[Required]
	[Column("name")]
	[MaxLength(100)] // Assuming a maximum length of 100 characters for the name
	public string Name { get; set; }
		
	[Required]
	[Column("check_in_time")]
	public TimeOnly CheckInTime { get; set; }

	[Required]
	[Column("check_out_time")]
	public TimeOnly CheckOutTime { get; set; }
}
