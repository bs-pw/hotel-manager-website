using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using System.Text;
using Microsoft.Extensions.Configuration;
using backend.Models;
using BCrypt.Net;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public AuthController(IConfiguration configuration, AppDbContext appDbContext)
    {
        _configuration = configuration;
        _context = appDbContext;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.app_user
            .FirstOrDefaultAsync(u => u.UsernameMail == request.Username);

        if (user == null)
            return Unauthorized();

        var result = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);  

        if (result == false)
        {
            return Unauthorized();
         
        }

        var role = user.UserTypeId switch
        {
            1 => "admin",
            2 => "employee",
            3 => "client",
            _ => "unknown"
        };

        var token = GenerateJwtToken(user.UsernameMail, role, user.Id.ToString());
        return Ok(new { token });
    }

    private string GenerateJwtToken(string username, string role, string id)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role),
            new Claim(ClaimTypes.NameIdentifier, id)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured"))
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
