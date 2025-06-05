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
    public async Task<ActionResult<IEnumerable<ContactInformation>>> GetContactInformations()
    {
        _logger.LogInformation("Getting all contact information");
        return await _context.contact_information
            .ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ContactInformation>> GetContactInformation(int id)
    {
        var contactInformation = await _context.contact_information
            .FirstOrDefaultAsync(u => u.Id == id);

        if (contactInformation == null)
        {
            return NotFound();
        }

        return Ok(contactInformation);
    }

    [HttpPost]
    public async Task<ActionResult<ContactInformation>> CreateContactInformation(CreateContactInformationDto dto)
    {
        ContactInformation contactInformation = new()
        {
            ContactInformationTypeId = dto.ContactInformationTypeId,
            Info = dto.Info,
            Date = dto.Date
        };

        _context.contact_information.Add(contactInformation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetContactInformations), new { id = contactInformation.Id }, contactInformation);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContactInformation(int id)
    {
        var contactInformation = await _context.contact_information.FindAsync(id);
        if (contactInformation == null)
        {
            return NotFound();
        }

        _context.contact_information.Remove(contactInformation);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContactInformation(int id, CreateContactInformationDto dto)
    {
        var contactInformation = await _context.contact_information.FindAsync(id);
        if (contactInformation == null)
        {
            return NotFound();
        }
        
        contactInformation.ContactInformationTypeId = dto.ContactInformationTypeId;
        contactInformation.Info = dto.Info;
        contactInformation.Date = dto.Date;

        _context.contact_information.Update(contactInformation);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
