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
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ContactInformationType>> GetContactInformationType(int id)
    {
        var contact = await _context.contact_information_type
            .FirstOrDefaultAsync(u => u.Id == id);

        if (contact == null)
        {
            return NotFound();
        }

        return Ok(contact);
    }

    [HttpPost]
    public async Task<ActionResult<ContactInformationType>> CreateContactInformationType(CreateContactInformationTypeDto dto)
    {
        ContactInformationType contact = new()
        {
            TypeName = dto.TypeName,
        };

        _context.contact_information_type.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetContactInformationTypes), new { id = contact.Id }, contact);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContactInformationType(int id)
    {
        var contact = await _context.contact_information_type.FindAsync(id);
        if (contact == null)
        {
            return NotFound();
        }

        _context.contact_information_type.Remove(contact);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContactInformationType(int id, CreateContactInformationTypeDto dto)
    {
        var contactInformationType = await _context.contact_information_type.FindAsync(id);
        if (contactInformationType == null)
        {
            return NotFound();
        }
        
        contactInformationType.TypeName = dto.TypeName;

        _context.contact_information_type.Update(contactInformationType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
