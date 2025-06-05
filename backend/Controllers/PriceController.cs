using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<PriceController> _logger;

    public PriceController(AppDbContext context, ILogger<PriceController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Price>>> GetPrices()
    {
        _logger.LogInformation("Getting all Prices");
        return await _context.price
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Price>> GetPrice(int id)
    {
        var price = await _context.price
            .Include(r => r.RoomType)
            .Include(r => r.RoomType.RoomStandard)
            .Include(r => r.RoomType.Hotel)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (price == null)
        {
            return NotFound();
        }

        return Ok(price);
    }

    [HttpPost]
    public async Task<ActionResult<Price>> CreatePrice(CreatePriceDto dto)
    {
        Price price = new()
        {
            RoomTypeId = dto.RoomTypeId,
            PriceValue = dto.PriceValue,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        _context.price.Add(price);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPrices), new { id = price.Id }, price);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePrice(int id)
    {
        var price = await _context.price.FindAsync(id);
        if (price == null)
        {
            return NotFound();
        }

        _context.price.Remove(price);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePrice(int id, CreatePriceDto dto)
    {
        var price = await _context.price.FindAsync(id);
        if (price == null)
        {
            return NotFound();
        }
        
        price.RoomTypeId = dto.RoomTypeId;
        price.PriceValue = dto.PriceValue;
        price.StartDate = dto.StartDate;
        price.EndDate = dto.EndDate;

        _context.price.Update(price);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
