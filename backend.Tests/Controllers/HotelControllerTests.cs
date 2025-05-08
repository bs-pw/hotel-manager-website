using NUnit.Framework;
using Microsoft.Extensions.Logging;
using Moq;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[TestFixture]
public class HotelControllerTests
{
    private HotelController _controller;
    private AppDbContext _context;

    // gets executed once
    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        _context = new AppDbContext(options);
        var logger = new Mock<ILogger<HotelController>>();
        _controller = new HotelController(_context, logger.Object);
    }
        
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.hotel.RemoveRange(_context.hotel);
        _context.SaveChanges();

    }
    [Test]
    public async Task GetHotels_Returns0Hotels()
    {

        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        Assert.That(hotels.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetHotels_Returns1Hotel()
    {
        _context.hotel.AddRange(new List<Hotel>
        {
            new Hotel
            {
                Id = 1,
                Name = "Test Hotel 1",
                Category = "3-star",
                Country = "Poland",
                Address = "Main Street 1",
                PostalCode = "00-001",
                CheckInTime = new TimeOnly(14, 0),
                CheckOutTime = new TimeOnly(11, 0),
                PhoneNumber = "+48123456789",
                Email = "test1@example.com",
                Description = "Test hotel 1"
            }
        });
        _context.SaveChanges();

        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        Assert.That(hotels.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task GetHotels_CorrectNames()
    {
        _context.hotel.AddRange(new List<Hotel>
        {
            new Hotel
            {
                Id = 1,
                Name = "Test Hotel 1",
                Category = "3-star",
                Country = "Poland",
                Address = "Main Street 1",
                PostalCode = "00-001",
                CheckInTime = new TimeOnly(14, 0),
                CheckOutTime = new TimeOnly(11, 0),
                PhoneNumber = "+48123456789",
                Email = "test1@example.com",
                Description = "Test hotel 1"
            }
        });
        _context.SaveChanges();

        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        Assert.That(hotels[0].Name, Is.EqualTo("Test Hotel 1"));
    }

}