using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AmenityTypeController> _logger;

    public PersonController(AppDbContext context, ILogger<AmenityTypeController> logger)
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

    // [HttpGet("{id}")]
    // [HttpPost]
}