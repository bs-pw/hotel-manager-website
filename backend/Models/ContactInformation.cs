using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class ContactInformation
{
    [Column("info_id")]
    public int Id { get; set; }

    [Column("contact_information_type_info_type_id")]
    public int ContactInformationTypeId { get; set; }

    [Column("info")]
    public string Info { get; set; } = null!;

    [Column("date")]
    public DateOnly Date { get; set; }
}

public class CreateContactInformationDto
{
    public int ContactInformationTypeId { get; set; }
    public string Info { get; set; } = null!;
    public DateOnly Date { get; set; }
}
