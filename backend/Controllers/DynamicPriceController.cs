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
        var roomTypePrice = await _context.price
            .FirstOrDefaultAsync(u => u.RoomTypeId == request.RoomTypeId);

        if (roomTypePrice == null)
        {
            return NotFound("Base price not found.");
        }

        decimal price = 0; 
        decimal basePrice = roomTypePrice.PriceValue;

        var hotelId = await _context.room_type
            .Where(rt => rt.Id == request.RoomTypeId)
            .Select(rt => rt.HotelId)
            .FirstOrDefaultAsync();

        if (hotelId == 0)
        {
            return NotFound("Hotel not found for given RoomType.");
        }
        int totalDays;
        if (request.EndDate != request.StartDate)
        {
            totalDays = (request.EndDate - request.StartDate).Days + 1;
        }
        else
        {
            return BadRequest("EndDate must be different from StartDate.");
        }

        // Occupancy
        bool weekendAdjusted = false;

        for (var day = 0; day < totalDays; day++)
        {
            var currentDate = request.StartDate.AddDays(day);

            var occupancyResult = await _context
            .Database
            .SqlQuery<HotelOccupancyResult>($"SELECT hotel_occupancy({hotelId}, {currentDate:yyyy-MM-dd}::DATE) AS hotel_occupancy")
            .AsNoTracking()
            .FirstOrDefaultAsync();
            var occupancyRate = occupancyResult?.hotel_occupancy ?? 0;

            if (occupancyRate >= 80)
            {
            price += basePrice * 1.25m;
            }
            else if (occupancyRate >= 50)
            {
            price += basePrice * 1.10m;
            }
            else
            {
            price += basePrice;
            }

            // działa inaczej, ale wcześniej w ogóle nie działało, xd 
            if (!weekendAdjusted && (currentDate.DayOfWeek == DayOfWeek.Friday || currentDate.DayOfWeek == DayOfWeek.Saturday))
            {
                price += basePrice * 1.15m;
                weekendAdjusted = true;
            }
        }


        // Summer
        if (request.StartDate.Month >= 6 && request.StartDate.Month <= 9)
        {
            price *= 1.20m;
        }

        price = Math.Round(price, 2);

        return Ok(price);
    }
}
