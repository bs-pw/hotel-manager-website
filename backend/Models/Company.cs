using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Company
{
    [Key]
    [Column("client_id")]
    public int Id { get; set; }

    [Column("company_name")]
    public string CompanyName { get; set; } = null!;

    [Column("tax_id")]
    public required string TaxId { get; set; } = null!;

    [ForeignKey("Id")]
    public virtual Client Client { get; set; } = null!;
}

public class CreateCompanyDto
{
    public string UsernameMail { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int PreferredLanguage { get; set; }
    public string CompanyName { get; set; } = null!;
    public string TaxId { get; set; } = null!;
}

public class UpdateCompanyDto
{
    public string CompanyName { get; set; } = null!;
    public string TaxId { get; set; } = null!;
}
