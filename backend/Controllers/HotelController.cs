using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelController : ControllerBase
{
    private readonly IHotelService _hotelService;
    private readonly ILogger<HotelController> _logger;

    public HotelController(IHotelService hotelService, ILogger<HotelController> logger)
    {
        _hotelService = hotelService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hotel>>> GetHotels()
    {
        _logger.LogInformation("Getting all Hotels");
        var Hotels = await _hotelService.GetAllHotels();
        return Ok(Hotels);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Hotel>> GetHotel(int id)
    {
        _logger.LogInformation($"Getting Hotel with ID: {id}");
        var Hotel = await _hotelService.GetHotelById(id);

        if (Hotel == null)
        {
            return NotFound();
        }

        return Ok(Hotel);
    }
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
