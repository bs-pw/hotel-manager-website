using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class PreferredLanguage
{
    [Key]
    [Column("language_id")]
    public int LanguageId { get; set; }

    [Column("language_name")]
    public string LanguageName { get; set; } = null!;
}