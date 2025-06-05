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
    
    [HttpGet("{id}")]
    public async Task<ActionResult<ContactInformationField>> GetContactInformationField(int id)
    {
        var contact = await _context.contact_information_field
            .FirstOrDefaultAsync(u => u.Id == id);

        if (contact == null)
        {
            return NotFound();
        }

        return Ok(contact);
    }

    [HttpPost]
    public async Task<ActionResult<ContactInformationField>> CreateContactInformationField(CreateContactInformationFieldDto dto)
    {
        ContactInformationField contact = new()
        {
            ContactInformationId = dto.ContactInformationId,
            ClientId = dto.ClientId,
        };

        _context.contact_information_field.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetContactInformationFields), new { id = contact.Id }, contact);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContactInformationField(int id)
    {
        var contact = await _context.contact_information_field.FindAsync(id);
        if (contact == null)
        {
            return NotFound();
        }

        _context.contact_information_field.Remove(contact);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContactInformationField(int id, CreateContactInformationFieldDto dto)
    {
        var contactInformationField = await _context.contact_information_field.FindAsync(id);
        if (contactInformationField == null)
        {
            return NotFound();
        }
        
        contactInformationField.ContactInformationId = dto.ContactInformationId;
        contactInformationField.ClientId = dto.ClientId;

        _context.contact_information_field.Update(contactInformationField);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
