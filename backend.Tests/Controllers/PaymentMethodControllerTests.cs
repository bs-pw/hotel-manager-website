using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class PaymentMethodControllerTests
{
    private PaymentMethodController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "PaymentMethodTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new PaymentMethodController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.payment_method.RemoveRange(_context.payment_method);
        _context.SaveChanges();
    }

    #region GetPaymentMethods Tests

    [Test]
    public async Task GetPaymentMethods_Returns0Items()
    {
        var result = await _controller.GetPaymentMethods();
        var methods = result.Value as List<PaymentMethod>;
        Assert.That(methods, Is.Not.Null);
        Assert.That(methods!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetPaymentMethods_Returns1Item()
    {
        await CreatePaymentMethodInDb(CreateTestPaymentMethodDto());

        var result = await _controller.GetPaymentMethods();
        var methods = result.Value as List<PaymentMethod>;
        Assert.That(methods, Is.Not.Null);
        Assert.That(methods!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetPaymentMethod Tests

    [Test]
    public async Task GetPaymentMethod_ReturnsItem_WhenExists()
    {
        var created = await CreatePaymentMethodInDb(CreateTestPaymentMethodDto());

        var result = await _controller.GetPaymentMethod(created.MethodId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var method = okResult!.Value as PaymentMethod;
        Assert.That(method, Is.Not.Null);
        Assert.That(method!.MethodId, Is.EqualTo(created.MethodId));
    }

    [Test]
    public async Task GetPaymentMethod_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetPaymentMethod(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreatePaymentMethod Tests

    [Test]
    public async Task CreatePaymentMethod_CreatesItem_WithValidData()
    {
        var dto = CreateTestPaymentMethodDto();

        var result = await _controller.CreatePaymentMethod(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var method = createdResult!.Value as PaymentMethod;

        Assert.That(method!.MethodName, Is.EqualTo(dto.MethodName));

        var saved = await _context.payment_method.FirstOrDefaultAsync(i => i.MethodId == method.MethodId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdatePaymentMethod Tests

    [Test]
    public async Task UpdatePaymentMethod_UpdatesItem_WhenExists()
    {
        var created = await CreatePaymentMethodInDb(CreateTestPaymentMethodDto());

        var dto = new CreatePaymentMethodDto
        {
            MethodName = "Updated Method"
        };

        var result = await _controller.UpdatePaymentMethod(created.MethodId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.payment_method.FindAsync(created.MethodId);
        Assert.That(updated!.MethodName, Is.EqualTo(dto.MethodName));
    }

    [Test]
    public async Task UpdatePaymentMethod_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestPaymentMethodDto();
        var result = await _controller.UpdatePaymentMethod(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeletePaymentMethod Tests

    [Test]
    public async Task DeletePaymentMethod_DeletesItem_WhenExists()
    {
        var created = await CreatePaymentMethodInDb(CreateTestPaymentMethodDto());

        var result = await _controller.DeletePaymentMethod(created.MethodId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.payment_method.FindAsync(created.MethodId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeletePaymentMethod_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeletePaymentMethod(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreatePaymentMethodDto CreateTestPaymentMethodDto()
    {
        return new CreatePaymentMethodDto
        {
            MethodName = "Test Method"
        };
    }

    private async Task<PaymentMethod> CreatePaymentMethodInDb(CreatePaymentMethodDto dto)
    {
        var result = await _controller.CreatePaymentMethod(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var method = createdResult!.Value as PaymentMethod;
        return method!;
    }

    #endregion
}