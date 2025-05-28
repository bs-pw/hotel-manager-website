using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactInformationFieldController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ContactInformationFieldController> _logger;

    public ContactInformationFieldController(AppDbContext context, ILogger<ContactInformationFieldController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContactInformationField>>> GetContactInformationFields()
    {
        _logger.LogInformation("Getting all contact information fields");
        return await _context.contact_information_field
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
