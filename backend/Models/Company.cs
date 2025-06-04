using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class Company
{
    [Key]
    [Column("client_id")]
    public int Id { get; set; }

    [Column("company_name")]
    public string CompanyName { get; set; } = null!;

    [Column("tax_id")]
    public int TaxId { get; set; }

    [ForeignKey("Id")]
    public virtual Client Client { get; set; } = null!;
}

public class CreateCompanyDto
{
    public string CompanyName { get; set; } = null!;
    public int TaxId { get; set; }
}
