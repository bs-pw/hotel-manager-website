using System.ComponentModel.DataAnnotations.Schema;
using backend.Models.Common;
namespace backend.Models;

public class Client
{
    [Column("client_id")]
    public int Id { get; set; }

    [Column("preferred_language")]
    public string? PreferredLanguage { get; set; }
}
