using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class ContactInformationField
{
    [Column("id")]
    public int Id { get; set; }

    [Column("contact_information_info_id")]
    public int ContactInformationId { get; set; }

    [Column("client_client_id")]
    public int ClientId { get; set; }
}

public class CreateContactInformationFieldDto
{
    public int ContactInformationId { get; set; }
    public int ClientId { get; set; }
}
