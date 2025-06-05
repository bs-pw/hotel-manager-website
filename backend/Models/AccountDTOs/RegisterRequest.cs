
public class RegisterRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
    public int UserTypeTypeId { get; set; } // 1=Admin, 2=Employee, 3=Client
}