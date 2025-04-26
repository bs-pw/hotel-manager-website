using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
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

    private string GenerateJwtToken(string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "user"),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("asjkfgnsabflasjfgnzkjahsvdfbaiuyefrv6823yekbasdmk,,Bfhaskvfn,"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "http://localhost",
            audience: "http://localhost",
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
