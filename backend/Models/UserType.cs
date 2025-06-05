using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class UserType
{
    [Key]
    [Column("type_id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;
}

public class CreateUserTypeDto
{
    public string Name { get; set; } = null!;
}
