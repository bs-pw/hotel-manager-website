using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class ExtrasType
{
    [Column("extras_type_id")]
    public int Id { get; set; }
    
    [Column("type_name")]
    public string Name { get; set; } = null!;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("description")]
    public string? Description { get; set; } = null!;
}

public class CreateExtrasTypeDto
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Description { get; set; } = null!;
}
