using backend.Models.Common;
namespace backend.Models;
class Company : Client
{
    [Column("company_name")]
    public string CompanyName;
    [Coulm("tax_id")]
    public int TaxId;
}