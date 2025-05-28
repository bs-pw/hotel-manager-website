using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactInformationController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ContactInformationController> _logger;

    public ContactInformationController(AppDbContext context, ILogger<ContactInformationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContactInformation>>> GetContactInformation()
    {
        _logger.LogInformation("Getting all contact information");
        return await _context.contact_information
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
