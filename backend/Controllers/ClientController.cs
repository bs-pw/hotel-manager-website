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

    // [HttpGet("{id}")]
    // [HttpPost]
}