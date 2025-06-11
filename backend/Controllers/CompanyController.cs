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
        return await _context.company_t
            .Include(a => a.Client)
            .ToListAsync();
    }
    
    [Authorize(Roles = "admin,employee")]
    [HttpGet("{id}")]
    public async Task<ActionResult<Company>> GetCompany(int id)
    {
        var company = await _context.company_t
            .Include(a => a.Client)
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

        Company company = new()
        {
            Id = client.Id,
            CompanyName = dto.CompanyName,
            TaxId = dto.TaxId
        };

        _context.company_t.Add(company);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCompanies), new { id = company.Id }, company);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        var company = await _context.company_t.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }

        _context.company_t.Remove(company);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin,employee")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCompany(int id, UpdateCompanyDto dto)
    {
        var company = await _context.company_t.FindAsync(id);
        if (company == null)
        {
            return NotFound();
        }
        
        company.CompanyName = dto.CompanyName;
        company.TaxId = dto.TaxId;

        _context.company_t.Update(company);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}