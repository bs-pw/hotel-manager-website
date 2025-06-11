using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers;
[ApiController]
[Route("api/[controller]")]

public class PaymentController : ControllerBase
{
    private readonly AppDbContext _context;

    public PaymentController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
    {
        return await _context.payment.ToListAsync(); 
    }

    // [Authorize(Roles = "admin,employee")] fix with jwt
    [HttpGet("{id}")]
    public async Task<ActionResult<Payment>> GetPayment(long id)
    {
        var payment = await _context.payment.FirstOrDefaultAsync(p => p.PaymentId == id);

        if (payment == null)
        {
            return NotFound();
        }

        return Ok(payment);
    }

    [Authorize(Roles = "admin,employee")]
    [HttpPost]
    public async Task<ActionResult<Payment>> CreatePayment(CreatePaymentDto dto)
    {
        Payment payment = new()
        {
            PaymentMethodMethodId = dto.PaymentMethodMethodId,
            Amount = dto.Amount,
            PaymentDate = dto.PaymentDate,
            ReservationStateChronologyChronologyId = dto.ReservationStateChronologyChronologyId,
            ReservationStateChronologyReservationReservationId = dto.ReservationStateChronologyReservationReservationId
        };

        _context.payment.Add(payment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPayments), new { id = payment.PaymentId }, payment);
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePayment(long id)
    {
        var payment = await _context.payment.FindAsync(id);
        if (payment == null)
        {
            return NotFound();
        }

        _context.payment.Remove(payment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePayment(long id, CreatePaymentDto dto)
    {
        var payment = await _context.payment.FindAsync(id);
        if (payment == null)
        {
            return NotFound();
        }

        payment.PaymentMethodMethodId = dto.PaymentMethodMethodId;
        payment.Amount = dto.Amount;
        payment.PaymentDate = dto.PaymentDate;
        payment.ReservationStateChronologyChronologyId = dto.ReservationStateChronologyChronologyId;
        payment.ReservationStateChronologyReservationReservationId = dto.ReservationStateChronologyReservationReservationId;

        _context.payment.Update(payment);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
