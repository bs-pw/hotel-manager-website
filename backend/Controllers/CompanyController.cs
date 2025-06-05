using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize(Roles = "admin,employee")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Company>>> GetCompanies()
    {
        _logger.LogInformation("Getting all Companys");
        return await _context.company.ToListAsync();
    }
    
    [Authorize(Roles = "admin,employee")]
    [HttpGet("{id}")]
    public async Task<ActionResult<Company>> GetCompany(int id)
    {
        var company = await _context.company
            .FirstOrDefaultAsync(u => u.Id == id);

        if (company == null)
        {
            return NotFound();
        }

        return Ok(company);
    }

    [HttpPost]
    public async Task<ActionResult<Company>> CreateCompany(CreateCompanyDto dto)
    {
        Company company = new()
        {
            CompanyName = dto.CompanyName,
            TaxId = dto.TaxId
        };

        _context.company.Add(company);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCompanies), new { id = company.Id }, company);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        var company = await _context.company.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }

        _context.company.Remove(company);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin,employee")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCompany(int id, CreateCompanyDto dto)
    {
        var company = await _context.company.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }
        
        company.CompanyName = dto.CompanyName;
        company.TaxId = dto.TaxId;

        _context.company.Update(company);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}