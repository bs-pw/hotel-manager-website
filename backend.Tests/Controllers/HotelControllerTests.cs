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

    // gets executed before every test
    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        _context = new AppDbContext(options);
        _context.hotel.AddRange(new List<Hotel>
        {
            new Hotel { Id = 1, Name = "Test Hotel 1" },
            new Hotel { Id = 2, Name = "Test Hotel 2" }
        });
        _context.SaveChanges();

        var logger = new Mock<ILogger<HotelController>>();
        _controller = new HotelController(_context, logger.Object);
    }

    [Test]
    public async Task GetHotels_ReturnsAllHotels()
    {
        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        // Assert.That(IsNotNull(result));
        Assert.That(hotels.Count, Is.EqualTo(2));
    }

    // gets executed after every test
    [TearDown]
    public void TearDown()
    {
        if (_context != null)
        {
            _context.hotel.RemoveRange(_context.hotel);
            _context.SaveChanges();
            _context.Dispose();
            _context = null;
        }
    }
}