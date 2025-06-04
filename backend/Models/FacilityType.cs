using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class FacilityType
{
    [Column("facility_id")]
    public int Id { get; set; }

    [Column("facility_name")]
    public string Name { get; set; } = null!;

    [Column("description")]
    public string? Description { get; set; } = null!;
}

public class CreateFacilityTypeDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; } = null!;
}
