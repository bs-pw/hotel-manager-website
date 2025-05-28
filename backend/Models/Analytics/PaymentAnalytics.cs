using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;
public class PaymentAnalytics
{
    [Column("year")]
    public int Year { get; set; }

    [Column("month")]
    public int Month { get; set; }

    [Column("payment_method_method_id")]
    public int PaymentMethodMethodId { get; set; }

    [Column("transaction_count")]
    public int TransactionCount { get; set; }

    [Column("total_revenue")]
    public decimal TotalRevenue { get; set; }

    [Column("average_transaction_value")]
    public decimal AverageTransactionValue { get; set; }

    [ForeignKey("PaymentMethodMethodId")]
    public virtual PaymentMethod PaymentMethod { get; set; } = null!;
}
