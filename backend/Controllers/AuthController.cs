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

    // [HttpPost("login")]
    // public IActionResult Login([FromBody] LoginRequest request)
    // {
    //     // Change to communication with database
    //     if (request.Username == "admin" && request.Password == "password")
    //     {
    //         var token = GenerateJwtToken("Administrator");
    //         return Ok(new { token });
    //     }
    //     if (request.Username == "user" && request.Password == "password")
    //     {
    //         var token = GenerateJwtToken("User");
    //         return Ok(new { token });
    //     }

    //     return Unauthorized();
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
