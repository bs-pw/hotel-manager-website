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
    
    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentMethod>> GetPaymentMethod(int id)
    {
        var paymentMethod = await _context.payment_method
            .FirstOrDefaultAsync(u => u.MethodId == id);

        if (paymentMethod == null)
        {
            return NotFound();
        }

        return Ok(paymentMethod);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentMethod>> CreatePaymentMethod(CreatePaymentMethodDto dto)
    {
        PaymentMethod paymentMethod = new()
        {
            MethodName = dto.MethodName
        };

        _context.payment_method.Add(paymentMethod);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPaymentMethods), new { id = paymentMethod.MethodId }, paymentMethod);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePaymentMethod(int id)
    {
        var paymentMethod = await _context.payment_method.FindAsync(id);
        if (paymentMethod == null)
        {
            return NotFound();
        }

        _context.payment_method.Remove(paymentMethod);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePaymentMethod(int id, CreatePaymentMethodDto dto)
    {
        var paymentMethod = await _context.payment_method.FindAsync(id);
        if (paymentMethod == null)
        {
            return NotFound();
        }
        
        paymentMethod.MethodName = dto.MethodName;

        _context.payment_method.Update(paymentMethod);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
