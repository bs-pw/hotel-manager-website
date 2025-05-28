using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentMethodController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<PaymentMethodController> _logger;

    public PaymentMethodController(AppDbContext context, ILogger<PaymentMethodController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentMethod>>> GetPaymentMethods()
    {
        _logger.LogInformation("Getting Payment Methods");
        return await _context.payment_method.ToListAsync();
    }
}
