using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationController> _logger;

    public ReservationController(AppDbContext context, ILogger<ReservationController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.reservation
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
