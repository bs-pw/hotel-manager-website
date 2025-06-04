using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ClientController> _logger;

    public ClientController(AppDbContext context, ILogger<ClientController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClients()
    {
        _logger.LogInformation("Getting all Clients");
        return await _context.client
            .AsNoTracking()
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.client
            .FirstOrDefaultAsync(u => u.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        return Ok(client);
    }

    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient(CreateClientDto dto)
    {
        Client client = new()
        {
            PreferredLanguage = dto.PreferredLanguage
        };

        _context.client.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClients), new { id = client.Id }, client);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.client.FindAsync(id);
        if (client == null)
        {
            return NotFound();
        }

        _context.client.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}