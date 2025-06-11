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
public class DynamicPriceController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public DynamicPriceController(IConfiguration configuration, AppDbContext appDbContext)
    {
        _configuration = configuration;
        _context = appDbContext;
    }

    [HttpPost("getDynamicPrice")]
    public async Task<IActionResult> GetDynamicPrice([FromBody] DynamicPriceRequest request)
    {
        var basePrice = await _context.price
            .FirstOrDefaultAsync(u => u.RoomTypeId == request.RoomTypeId);

        if (basePrice == null)
        {
            return NotFound("Base price not found.");
        }

        var price = basePrice.PriceValue;

        //TODO w zaleznosci od zajetosci hotelu tym drozej
        //TODO w zaleznosci od sezonu tym drozej

        return Ok(price);
    }
}
