using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Client
{
    [Column("client_id")]
    public int Id { get; set; }

    [Column("preferred_language_language_id")]
    public int PreferredLanguageId { get; set; }

    [ForeignKey("PreferredLanguageId")]
    public PreferredLanguage Language { get; set; } = null!;
}

public class CreateClientDto
{
    public string UsernameMail { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int PreferredLanguage { get; set; }
}

public class UpdateClientDto
{
    public int PreferredLanguage { get; set; }
}
