using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Hotel : Basic
{
		[Column("name")]
    public string Name { get; set; }
		
		[Column("check_in_time")]
    public TimeOnly CheckInTime { get; set; }

		[Column("check_out_time")]
		public TimeOnly CheckOutTime { get; set; }
}
