using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class AmenityType
{
    [Column("amenity_id")]
    public int Id { get; set; }

    [Column("type_name")]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;
}

public class CreateAmenityTypeDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
}
