//TODO commented
// using backend.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace backend.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class PriceAnalyticsController : ControllerBase
// {
//     private readonly AppDbContext _context;
//     private readonly ILogger<PriceAnalyticsController> _logger;

//     public PriceAnalyticsController(AppDbContext context, ILogger<PriceAnalyticsController> logger)
//     {
//         _context = context;
//         _logger = logger;
//     }

//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<PriceAnalytics>>> GetAmenityTypes()
//     {
//         _logger.LogInformation("Getting all Amenity Types");
//         return await _context.price_analytics.ToListAsync();
//     }

//     // [HttpGet("{id}")]
//     // [HttpPost]
// }
