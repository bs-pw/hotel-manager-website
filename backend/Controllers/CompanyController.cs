using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<CompanyController> _logger;

    public CompanyController(AppDbContext context, ILogger<CompanyController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
    {
        _logger.LogInformation("Getting all Companys");
        return await _context.company.ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}