using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Configuration;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // [HttpPost("register")]
    // public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    // {
    //     if (await _context.AppUsers.AnyAsync(u => u.UsernameMail == request.Username))
    //         return BadRequest("User already exists");

    //     var hasher = new PasswordHasher<AppUser>();
    //     var user = new AppUser
    //     {
    //         UsernameMail = request.Username,
    //         UserTypeTypeId = request.UserTypeTypeId,
    //         PasswordHash = hasher.HashPassword(null, request.Password)
    //     };

    //     _context.AppUsers.Add(user);
    //     await _context.SaveChangesAsync();

    //     return Ok("User registered");
    // }


    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (request.Username == "admin" && request.Password == "password")
        {
            var token = GenerateJwtToken("admin");
            return Ok(new { token });
        }
        if (request.Username == "employee" && request.Password == "password")
        {
            var token = GenerateJwtToken("employee");
            return Ok(new { token });
        }

        return Unauthorized();
    }

    private string GenerateJwtToken(string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "user"),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
        );
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
