using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class PaymentControllerTests
{
    private PaymentController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "PaymentTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności (PaymentMethod, ReservationStateChronology)
        _context.payment_method.Add(new PaymentMethod { MethodId = 1, MethodName = "Card" });
        _context.reservation_state_chronology.Add(new ReservationStateChronology
        {
            ChronologyId = 1,
            ReservationReservationId = 1,
            Date = DateTime.Now,
            ReservationStateStateId = 1
        });
        _context.SaveChanges();

        _controller = new PaymentController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.payment.RemoveRange(_context.payment);
        _context.SaveChanges();
    }

    #region GetPayments Tests

    [Test]
    public async Task GetPayments_Returns0Payments()
    {
        var result = await _controller.GetPayments();
        var payments = result.Value as List<Payment>;
        Assert.That(payments, Is.Not.Null);
        Assert.That(payments!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetPayments_Returns1Payment()
    {
        await CreatePaymentInDb(CreateTestPaymentDto());

        var result = await _controller.GetPayments();
        var payments = result.Value as List<Payment>;
        Assert.That(payments, Is.Not.Null);
        Assert.That(payments!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetPayment Tests

    [Test]
    public async Task GetPayment_ReturnsPayment_WhenExists()
    {
        var created = await CreatePaymentInDb(CreateTestPaymentDto());

        var result = await _controller.GetPayment(created.PaymentId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var payment = okResult!.Value as Payment;
        Assert.That(payment, Is.Not.Null);
        Assert.That(payment!.PaymentId, Is.EqualTo(created.PaymentId));
    }

    [Test]
    public async Task GetPayment_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetPayment(999L);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreatePayment Tests

    [Test]
    public async Task CreatePayment_CreatesPayment_WithValidData()
    {
        var dto = CreateTestPaymentDto();

        var result = await _controller.CreatePayment(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var payment = createdResult!.Value as Payment;

        Assert.That(payment!.Amount, Is.EqualTo(dto.Amount));
        Assert.That(payment.PaymentMethodMethodId, Is.EqualTo(dto.PaymentMethodMethodId));
        Assert.That(payment.ReservationStateChronologyChronologyId, Is.EqualTo(dto.ReservationStateChronologyChronologyId));
        Assert.That(payment.ReservationStateChronologyReservationReservationId, Is.EqualTo(dto.ReservationStateChronologyReservationReservationId));

        var saved = await _context.payment.FirstOrDefaultAsync(i => i.PaymentId == payment.PaymentId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdatePayment Tests

    [Test]
    public async Task UpdatePayment_UpdatesPayment_WhenExists()
    {
        var created = await CreatePaymentInDb(CreateTestPaymentDto());

        var dto = new CreatePaymentDto
        {
            PaymentMethodMethodId = 1,
            Amount = 200.00m,
            PaymentDate = DateTime.Now.AddDays(1),
            ReservationStateChronologyChronologyId = 1,
            ReservationStateChronologyReservationReservationId = 1
        };

        var result = await _controller.UpdatePayment(created.PaymentId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.payment.FindAsync(created.PaymentId);
        Assert.That(updated!.Amount, Is.EqualTo(dto.Amount));
        Assert.That(updated.PaymentDate, Is.EqualTo(dto.PaymentDate));
    }

    [Test]
    public async Task UpdatePayment_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestPaymentDto();
        var result = await _controller.UpdatePayment(999L, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeletePayment Tests

    [Test]
    public async Task DeletePayment_DeletesPayment_WhenExists()
    {
        var created = await CreatePaymentInDb(CreateTestPaymentDto());

        var result = await _controller.DeletePayment(created.PaymentId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.payment.FindAsync(created.PaymentId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeletePayment_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeletePayment(999L);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreatePaymentDto CreateTestPaymentDto()
    {
        return new CreatePaymentDto
        {
            PaymentMethodMethodId = 1,
            Amount = 100.00m,
            PaymentDate = DateTime.Now,
            ReservationStateChronologyChronologyId = 1,
            ReservationStateChronologyReservationReservationId = 1
        };
    }

    private async Task<Payment> CreatePaymentInDb(CreatePaymentDto dto)
    {
        var result = await _controller.CreatePayment(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var payment = createdResult!.Value as Payment;
        return payment!;
    }

    #endregion
}