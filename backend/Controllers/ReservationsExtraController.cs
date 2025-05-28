using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsExtraController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationsExtraController> _logger;

    public ReservationsExtraController(AppDbContext context, ILogger<ReservationsExtraController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationsExtra>>> GetReservationExtras()
    {
        _logger.LogInformation("Getting all Amenity Types");
        return await _context.reservations_extra
            .Include(r => r.ExtrasType)
            .Include(r => r.Reservation)
            .ToListAsync();
    }

    // [HttpGet("{id}")]
    // [HttpPost]
}
