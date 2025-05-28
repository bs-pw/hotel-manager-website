using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationStateController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ReservationStateController> _logger;

    public ReservationStateController(AppDbContext context, ILogger<ReservationStateController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationState>>> GetReservationStates()
    {
        _logger.LogInformation("Getting Reservation States");
        return await _context.reservation_state.ToListAsync();
    }
}
