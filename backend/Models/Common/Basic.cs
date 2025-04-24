using System.ComponentModel.DataAnnotations.Schema;
namespace backend.Models.Common;

public class Basic
{
    [Column("id")]
    public int Id { get; set; }
}