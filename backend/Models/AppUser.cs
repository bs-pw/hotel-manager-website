using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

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
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("ClientId")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("UserTypeId")]
    public virtual UserType UserType { get; set; } = null!;
}

public class CreateAppUserDto
{
    public string UsernameMail { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int? EmployeeId { get; set; }
    public int? ClientId { get; set; }
    public int UserTypeId { get; set; }
}

public class UpdateAppUserDto
{
    public string? UsernameMail { get; set; }
    public string? Password { get; set; }
    public int? EmployeeId { get; set; }
    public int? ClientId { get; set; }
    public int? UserTypeId { get; set; }
}

public class ChangePasswordDto
{
    public string OldPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}

public class NoPasswordAppUserDto
{
    public long Id { get; set; }
    public string UsernameMail { get; set; } = null!;
    public int? EmployeeId { get; set; }
    public int? ClientId { get; set; }
    public int UserTypeId { get; set; }
    public virtual Employee Employee { get; set; } = null!;
    public virtual Client Client { get; set; } = null!;
    public virtual UserType UserType { get; set; } = null!;
}
