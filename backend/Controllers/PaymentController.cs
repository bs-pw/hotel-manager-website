//TODO commented
// using backend.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// // using Microsoft.AspNetCore.Authorization;

// namespace backend.Controllers;
// // [Authorize] use after login gets implemented
// [ApiController]
// [Route("api/[controller]")]

// public class PaymentController : ControllerBase
// {
//     private readonly AppDbContext _context;
//     private readonly ILogger<PaymentController> _logger;

//     public PaymentController(AppDbContext context, ILogger<PaymentController> logger)
//     {
//         _context = context;
//         _logger = logger;
//     }

//     [HttpGet]
//     public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
//     {
//         _logger.LogInformation("Getting all Payments");
//         return await _context.payment.ToListAsync(); 
//     }
// }
