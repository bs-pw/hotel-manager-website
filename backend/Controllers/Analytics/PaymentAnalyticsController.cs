// using backend.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace backend.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class PaymentAnalyticsController : ControllerBase
// {
//     private readonly AppDbContext _context;
//     private readonly ILogger<PaymentAnalyticsController> _logger;

//     public PaymentAnalyticsController(AppDbContext context, ILogger<PaymentAnalyticsController> logger)
//     {
//         _context = context;
//         _logger = logger;
//     }

//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<PaymentAnalytics>>> GetPaymentAnalytics()
//     {
//         _logger.LogInformation("Getting Payment Analytics");
//         return await _context.payment_analytics
//             .Include(p => p.PaymentMethod)
//             .ToListAsync();
//     }
// }
