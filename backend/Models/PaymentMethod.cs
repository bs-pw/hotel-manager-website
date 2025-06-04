using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class PaymentMethod
{
    [Key]
    [Column("method_id")]
    public int MethodId { get; set; }

    [Column("method_name")]
    public string MethodName { get; set; } = null!;
}

public class CreatePaymentMethodDto
{
    public string MethodName { get; set; } = null!;
}
