using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactInformationTypeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ContactInformationTypeController> _logger;

    public ContactInformationTypeController(AppDbContext context, ILogger<ContactInformationTypeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContactInformationType>>> GetContactInformationTypes()
    {
        _logger.LogInformation("Getting all contact information types");
        return await _context.contact_information_type
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
