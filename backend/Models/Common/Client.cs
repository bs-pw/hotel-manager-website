using System.ComponentModel.DataAnnotations.Schema;
namespace backend.Models.Common;

public class Client : Basic
{
    [Column("preferred_language")]
    public string PreferredLanguage { get; set; }
}
