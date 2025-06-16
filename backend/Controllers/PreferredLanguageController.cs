using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreferredLanguageController : ControllerBase
{
    private readonly AppDbContext _context;

    public PreferredLanguageController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PreferredLanguage>>> GetPreferredLanguages()
    {
        return await _context.preferred_language.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PreferredLanguage>> GetPreferredLanguage(int id)
    {
        var language = await _context.preferred_language.FindAsync(id);
        if (language == null)
        {
            return NotFound();
        }
        return Ok(language);
    }

    [HttpPost]
    public async Task<ActionResult<PreferredLanguage>> CreatePreferredLanguage(PreferredLanguage dto)
    {
        _context.preferred_language.Add(dto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPreferredLanguage), new { id = dto.LanguageId }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePreferredLanguage(int id, PreferredLanguage dto)
    {
        var language = await _context.preferred_language.FindAsync(id);
        if (language == null)
        {
            return NotFound();
        }

        language.LanguageName = dto.LanguageName;
        _context.preferred_language.Update(language);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePreferredLanguage(int id)
    {
        var language = await _context.preferred_language.FindAsync(id);
        if (language == null)
        {
            return NotFound();
        }

        _context.preferred_language.Remove(language);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}