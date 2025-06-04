using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class AmenityInHotel
{
    [Column("hotel_amenity_id")]
    public int Id { get; set; }

    [Column("hotel_hotel_id")]
    public int HotelId { get; set; }

    [ForeignKey("HotelId")]
    public Hotel Hotel { get; set; } = null!;

    [Column("amenity_type_amenity_id")]
    public int AmenityTypeId { get; set; }

    [ForeignKey("AmenityTypeId")]
    public AmenityType Type { get; set; } = null!;

    [Column("location")]
    public string Location { get; set; } = null!;
}

// Data Transfer Object
public class CreateAmenityInHotelDto
{
    public int HotelId { get; set; }
    public int AmenityTypeId { get; set; }
    public string Location { get; set; } = null!;
}
