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
        return await _context.person.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Person>> GetPerson(int id)
    {
        var person = await _context.person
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
        Person person = new()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
        };

        _context.person.Add(person);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPersons), new { id = person.Id }, person);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id)
    {
        var person = await _context.person.FindAsync(id);
        if (person == null)
        {
            return NotFound();
        }

        _context.person.Remove(person);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePerson(int id, CreatePersonDto dto)
    {
        var person = await _context.person.FindAsync(id);
        if (person == null)
        {
            return NotFound();
        }
        
        person.FirstName = dto.FirstName;
        person.LastName = dto.LastName;
        person.DateOfBirth = dto.DateOfBirth;
        person.Gender = dto.Gender;

        _context.person.Update(person);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}