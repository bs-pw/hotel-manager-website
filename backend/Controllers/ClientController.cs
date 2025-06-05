using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize(Roles = "admin,employee")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClients()
    {
        _logger.LogInformation("Getting all Clients");
        return await _context.client_t
            .AsNoTracking()
            .ToListAsync();
    }
    
    [Authorize(Roles = "admin,employee")]
    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.client_t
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

        _context.client_t.Add(client);
        await _context.SaveChangesAsync();

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        var appUser = new AppUser
        {
            UsernameMail = dto.UsernameMail,
            PasswordHash = hashedPassword,
            ClientId = client.Id,
            UserTypeId = 1 // Client
        };

        _context.app_user.Add(appUser);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClients), new { id = client.Id }, client);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.client_t.FindAsync(id);
        if (client == null)
        {
            return NotFound();
        }

        _context.client_t.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin,employee")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(int id, CreateClientDto dto)
    {
        var client = await _context.client_t.FindAsync(id);
        if (client == null)
        {
            return NotFound();
        }
        
        client.PreferredLanguage = dto.PreferredLanguage;

        _context.client_t.Update(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}