using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<PersonController> _logger;

    public PersonController(AppDbContext context, ILogger<PersonController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Person>>> GetPersons()
    {
        _logger.LogInformation("Getting all Persons");
        return await _context.person_t
            .Include(a => a.Client).ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Person>> GetPerson(int id)
    {
        var person = await _context.person_t
            .FirstOrDefaultAsync(u => u.Id == id);

        if (person == null)
        {
            return NotFound();
        }

        return Ok(person);
    }

    [HttpPost]
    public async Task<ActionResult<Person>> CreatePerson(CreatePersonDto dto)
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

        Person person = new()
        {
            Id = client.Id, 
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
        };

        _context.person_t.Add(person);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPersons), new { id = person.Id }, person);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id)
    {
        var person = await _context.person_t.FindAsync(id);
        if (person == null)
        {
            return NotFound();
        }

        _context.person_t.Remove(person);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePerson(int id, UpdatePersonDto dto)
    {
        var person = await _context.person_t.FindAsync(id);
        if (person == null)
        {
            return NotFound();
        }
        
        person.FirstName = dto.FirstName;
        person.LastName = dto.LastName;
        person.DateOfBirth = dto.DateOfBirth;
        person.Gender = dto.Gender;

        _context.person_t.Update(person);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}