using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class PriceControllerTests
{
    private PriceController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "PriceTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności RoomStandard, Hotel, RoomType
        _context.room_standard.Add(new RoomStandard { Id = 1, Name = "Standard", Description = "Standard room" });
        _context.hotel.Add(new Hotel
        {
            Id = 1,
            Name = "Test Hotel",
            Category = "3-star",
            Country = "PL",
            Address = "ul. Testowa 1",
            PostalCode = "00-000",
            CheckInTime = new TimeOnly(14, 0),
            CheckOutTime = new TimeOnly(11, 0),
            PhoneNumber = "123",
            Email = "test@test.pl",
            Description = ""
        });
        _context.room_type.Add(new RoomType
        {
            Id = 1,
            HotelId = 1,
            Capacity = 2,
            Name = "Standard",
            RoomStandardId = 1
        });
        _context.SaveChanges();

        _controller = new PriceController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.price.RemoveRange(_context.price);
        _context.SaveChanges();
    }

    #region GetPrices Tests

    [Test]
    public async Task GetPrices_Returns0Prices()
    {
        var result = await _controller.GetPrices();
        var prices = result.Value as List<Price>;
        Assert.That(prices, Is.Not.Null);
        Assert.That(prices!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetPrices_Returns1Price()
    {
        await CreatePriceInDb(CreateTestPriceDto());

        var result = await _controller.GetPrices();
        var prices = result.Value as List<Price>;
        Assert.That(prices, Is.Not.Null);
        Assert.That(prices!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetPrice Tests

    [Test]
    public async Task GetPrice_ReturnsPrice_WhenExists()
    {
        var created = await CreatePriceInDb(CreateTestPriceDto());

        var result = await _controller.GetPrice(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var price = okResult!.Value as Price;
        Assert.That(price, Is.Not.Null);
        Assert.That(price!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetPrice_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetPrice(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreatePrice Tests

    [Test]
    public async Task CreatePrice_CreatesPrice_WithValidData()
    {
        var dto = CreateTestPriceDto();

        var result = await _controller.CreatePrice(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var price = createdResult!.Value as Price;

        Assert.That(price!.RoomTypeId, Is.EqualTo(dto.RoomTypeId));
        Assert.That(price.PriceValue, Is.EqualTo(dto.PriceValue));
        Assert.That(price.StartDate, Is.EqualTo(dto.StartDate));
        Assert.That(price.EndDate, Is.EqualTo(dto.EndDate));

        var saved = await _context.price.FirstOrDefaultAsync(i => i.Id == price.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdatePrice Tests

    [Test]
    public async Task UpdatePrice_UpdatesPrice_WhenExists()
    {
        var created = await CreatePriceInDb(CreateTestPriceDto());

        var dto = new CreatePriceDto
        {
            RoomTypeId = 1,
            PriceValue = 200.00m,
            StartDate = new DateTime(2025, 7, 1),
            EndDate = new DateTime(2025, 7, 31)
        };

        var result = await _controller.UpdatePrice(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.price.FindAsync(created.Id);
        Assert.That(updated!.PriceValue, Is.EqualTo(dto.PriceValue));
        Assert.That(updated.StartDate, Is.EqualTo(dto.StartDate));
        Assert.That(updated.EndDate, Is.EqualTo(dto.EndDate));
    }

    [Test]
    public async Task UpdatePrice_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestPriceDto();
        var result = await _controller.UpdatePrice(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeletePrice Tests

    [Test]
    public async Task DeletePrice_DeletesPrice_WhenExists()
    {
        var created = await CreatePriceInDb(CreateTestPriceDto());

        var result = await _controller.DeletePrice(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.price.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeletePrice_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeletePrice(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreatePriceDto CreateTestPriceDto()
    {
        return new CreatePriceDto
        {
            RoomTypeId = 1,
            PriceValue = 100.00m,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 30)
        };
    }

    private async Task<Price> CreatePriceInDb(CreatePriceDto dto)
    {
        var result = await _controller.CreatePrice(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var price = createdResult!.Value as Price;
        return price!;
    }

    #endregion
}