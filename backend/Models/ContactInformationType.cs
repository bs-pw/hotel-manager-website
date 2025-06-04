using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class ContactInformationType
{
    [Column("info_type_id")]
    public int Id { get; set; }

    [Column("type_name")]
    public string TypeName { get; set; } = null!;
}

public class CreateContactInformationTypeDto
{
    public string TypeName { get; set; } = null!;
}
