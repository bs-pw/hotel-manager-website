using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Hotel
{
	[Column("hotel_id")]
	public int Id { get; set; }

	[Column("name")]
    public string Name { get; set; } = null!;

	[Column("category")]
	public string Category { get; set; } = null!;

	[Column("country")]
	public string Country { get; set; } = null!;

	[Column("address")]
	public string Address { get; set; } = null!;

	[Column("postal_code")]
	public string PostalCode { get; set; } = null!;
		
	[Column("check_in_time")]
    public TimeOnly CheckInTime { get; set; }

	[Column("check_out_time")]
	public TimeOnly CheckOutTime { get; set; }

	[Column("phone_number")]
	public string PhoneNumber { get; set; } = null!;

	[Column("email")]
	public string Email { get; set; } = null!;

	[Column("description")]
	public string? Description { get; set; } = null!;
}

public class CreateHotelDto
{
	public string Name { get; set; } = null!;
	public string Category { get; set; } = null!;
	public string Country { get; set; } = null!;
	public string Address { get; set; } = null!;
	public string PostalCode { get; set; } = null!;
	public TimeOnly CheckInTime { get; set; }
	public TimeOnly CheckOutTime { get; set; }
	public string PhoneNumber { get; set; } = null!;
	public string Email { get; set; } = null!;
	public string? Description { get; set; } = null!;
}
