using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExtrasTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExtrasTypeController> _logger;

    public ExtrasTypeController(AppDbContext context, ILogger<ExtrasTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExtrasType>>> GetExtrasTypes()
    {
        _logger.LogInformation("Getting all Extra Types");
        return await _context.extras_type
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ExtrasType>> GetExtrasType(int id)
    {
        var extras_type = await _context.extras_type
            .FirstOrDefaultAsync(u => u.Id == id);

        if (extras_type == null)
        {
            return NotFound();
        }

        return Ok(extras_type);
    }

    [HttpPost]
    public async Task<ActionResult<ExtrasType>> CreateExtrasType(CreateExtrasTypeDto dto)
    {
        ExtrasType extrasType = new()
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description
        };

        _context.extras_type.Add(extrasType);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetExtrasTypes), new { id = extrasType.Id }, extrasType);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExtrasType(int id)
    {
        var extrasType = await _context.extras_type.FindAsync(id);
        if (extrasType == null)
        {
            return NotFound();
        }

        _context.extras_type.Remove(extrasType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExtrasType(int id, CreateExtrasTypeDto dto)
    {
        var extrasType = await _context.extras_type.FindAsync(id);
        if (extrasType == null)
        {
            return NotFound();
        }
        
        extrasType.Name = dto.Name;
        extrasType.Price = dto.Price;
        extrasType.Description = dto.Description;

        _context.extras_type.Update(extrasType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
