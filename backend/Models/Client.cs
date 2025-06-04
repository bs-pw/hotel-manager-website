using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Client
{
    [Column("client_id")]
    public int Id { get; set; }

    [Column("preferred_language_language_id")]
    public int PreferredLanguage { get; set; }
}

public class CreateClientDto
{
    public int PreferredLanguage { get; set; }
}
