//TODO commented
// using backend.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace backend.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class ReservationStateChronologyController : ControllerBase
// {
//     private readonly AppDbContext _context;
//     private readonly ILogger<ReservationStateChronologyController> _logger;

//     public ReservationStateChronologyController(AppDbContext context, ILogger<ReservationStateChronologyController> logger)
//     {
//         _context = context;
//         _logger = logger;
//     }

//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<ReservationStateChronology>>> GetReservationStateChronologies()
//     {
//         _logger.LogInformation("Getting Reservation State Chronologies");
//         return await _context.reservation_state_chronology
//             .Include(r => r.Reservation)
//             .Include(r => r.ReservationState)
//             .ToListAsync();
//     }
// }
