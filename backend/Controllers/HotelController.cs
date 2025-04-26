using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
<<<<<<< Updated upstream
=======
using Microsoft.AspNetCore.Authorization;
>>>>>>> Stashed changes

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<HotelController> _logger;

    public HotelController(AppDbContext context, ILogger<HotelController> logger)
    {
        _context = context;
        _logger = logger;
    }

<<<<<<< Updated upstream
=======
    // [Authorize(Roles = "Administrator")]
>>>>>>> Stashed changes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHotels()
    {
        _logger.LogInformation("Getting all Hotels");
        return await _context.hotel.ToListAsync(); 
    }

    // [HttpGet("{id}")]
    // public async Task<ActionResult<Hotel>> GetHotel(int id)
    // {
    //     _logger.LogInformation($"Getting Hotel with ID: {id}");
    //     var hotel = await _context.Hotels.FindAsync(id);

    //     if (hotel == null)
    //     {
    //         return NotFound();
    //     }

    //     return hotel;
    // }
    // [HttpPost]
    // public async Task<ActionResult<Hotel>> CreateHotel([FromBody] HotelRequest request)
    // {
    //     if (string.IsNullOrWhiteSpace(request.Text))
    //     {
    //         return BadRequest("Hotel text cannot be empty");
    //     }

    //     _logger.LogInformation($"Creating new Hotel: {request.Text}");
    //     var newHotel = await _HotelService.AddHotel(request.Text);
        
    //     return CreatedAtAction(nameof(GetHotel), new { id = newHotel.Id }, newHotel);
    // }
}
