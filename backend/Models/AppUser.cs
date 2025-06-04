using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using backend.Models.Common;
namespace backend.Models;

public class AppUser
{
    [Key]
    [Column("user_id")]
    public long Id { get; set; }

    [Column("username_mail")]
    public string UsernameMail { get; set; } = null!;

    [Column("password_hash")]
    public string PasswordHash { get; set; } = null!;

    [Column("employee_employee_id")]
    public int? EmployeeId { get; set; }

    [Column("client_client_id")]
    public int? ClientId { get; set; }

    [Column("user_type_type_id")]
    public int UserTypeId { get; set; }

    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; }

    [ForeignKey("ClientId")]
    public virtual Client Client { get; set; }

    [ForeignKey("UserTypeId")]
    public virtual UserType UserType { get; set; } = null!;
}

public class CreateAppUserDto
{
    public string UsernameMail { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public int? EmployeeId { get; set; }
    public int? ClientId { get; set; }
    public int UserTypeId { get; set; }
}
