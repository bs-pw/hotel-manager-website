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
    public async Task GetHotels_Returns2Hotels()
    {
        _context.hotel.AddRange(new List<Hotel>
        {
            new Hotel { Id = 1, Name = "Test Hotel 1" },
            new Hotel { Id = 2, Name = "Test Hotel 2" }
        });
        _context.SaveChanges();

        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        Assert.That(hotels.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task GetHotels_CorrectNames()
    {
        _context.hotel.AddRange(new List<Hotel>
        {
            new Hotel { Id = 1, Name = "Test Hotel 1" }
        });
        _context.SaveChanges();

        var result = await _controller.GetHotels();
        var hotels = (result.Value as List<Hotel>)!;

        Assert.That(hotels[0].Name, Is.EqualTo("Test Hotel 1"));
    }

}