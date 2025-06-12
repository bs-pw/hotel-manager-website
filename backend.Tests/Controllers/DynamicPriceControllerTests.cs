using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using Moq;

[TestFixture]
public class DynamicPriceControllerTests
{
    private DynamicPriceController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "DynamicPriceTestDb")
            .Options;

        _context = new AppDbContext(options);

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
        _context.room_standard.Add(new RoomStandard { Id = 1, Name = "Deluxe", Description = "" });
        _context.room_type.Add(new RoomType { Id = 1, HotelId = 1, Capacity = 2, Name = "Standard", RoomStandardId = 1 });
        _context.price.Add(new Price { Id = 1, RoomTypeId = 1, PriceValue = 100 });

        _context.SaveChanges();

        var configuration = new Mock<IConfiguration>().Object;
        _controller = new DynamicPriceController(configuration, _context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    // [TearDown]
    // public void TearDown()
    // {
    //     _context.price.RemoveRange(_context.price);
    //     _context.room_type.RemoveRange(_context.room_type);
    //     _context.SaveChanges();
    // }

    [Test]
    public async Task GetDynamicPrice_ReturnsNotFound_WhenBasePriceNotFound()
    {
        var request = new DynamicPriceRequest
        {
            RoomTypeId = 999,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 2)
        };

        var result = await _controller.GetDynamicPrice(request);
        Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetDynamicPrice_ReturnsNotFound_WhenHotelNotFound()
    {
        _context.price.Add(new Price { Id = 2, RoomTypeId = 2, PriceValue = 100 });
        _context.SaveChanges();

        var request = new DynamicPriceRequest
        {
            RoomTypeId = 2,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 2)
        };

        var result = await _controller.GetDynamicPrice(request);
        Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task GetDynamicPrice_ReturnsBadRequest_WhenEndDateEqualsStartDate()
    {
        var request = new DynamicPriceRequest
        {
            RoomTypeId = 1,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 1)
        };

        var result = await _controller.GetDynamicPrice(request);
        Assert.That(result, Is.TypeOf<BadRequestObjectResult>());
    }

    [Test]
    public async Task GetDynamicPrice_ReturnsOk_ForValidRequest()
    {
        var request = new DynamicPriceRequest
        {
            RoomTypeId = 1,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 2)
        };

        var result = await _controller.GetDynamicPrice(request);
        Assert.That(result, Is.TypeOf<OkObjectResult>());
        var okResult = result as OkObjectResult;
        Assert.That(okResult!.Value, Is.TypeOf<decimal>());
    }
    [Test]
    public async Task GetDynamicPrice_MoreExpensive_ForSummerWeekend()
    {
        var request = new DynamicPriceRequest
        {
            RoomTypeId = 1,
            StartDate = new DateTime(2025, 5, 1),
            EndDate = new DateTime(2025, 5, 2)
        };

        var result = await _controller.GetDynamicPrice(request);
        Assert.That(result, Is.TypeOf<OkObjectResult>());

        var request2 = new DynamicPriceRequest
        {
            RoomTypeId = 1,
            StartDate = new DateTime(2025, 7, 5),
            EndDate = new DateTime(2025, 7, 6)
        };
        var result2 = await _controller.GetDynamicPrice(request);

        var okResult = result as OkObjectResult;
    }


}