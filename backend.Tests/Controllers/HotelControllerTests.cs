using NUnit.Framework;
using Microsoft.Extensions.Logging;
using Moq;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

[TestFixture]
public class HotelControllerTests
{
    private HotelController _controller;
    private AppDbContext _context;
    private Mock<ILogger<HotelController>> _mockLogger;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Use unique DB name
            .Options;
        _context = new AppDbContext(options);
        _mockLogger = new Mock<ILogger<HotelController>>();
        _controller = new HotelController(_context, _mockLogger.Object);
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

    #region GetHotels Tests

    [Test]
    public async Task GetHotels_Returns0Hotels_WhenNoHotelsExist()
    {
        // Act
        var result = await _controller.GetHotels();

        // Assert
        var hotels = (result.Value as List<Hotel>)!;
        Assert.That(hotels.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetHotels_Returns1Hotel_WhenOneHotelExists()
    {
        // Arrange
        _context.hotel.Add(CreateTestHotel(1));
        _context.SaveChanges();

        // Act
        var result = await _controller.GetHotels();

        // Assert
        var hotels = (result.Value as List<Hotel>)!;
        Assert.That(hotels.Count, Is.EqualTo(1));
    }

    [Test]
    public async Task GetHotels_ReturnsCorrectHotelData()
    {
        // Arrange
        var testHotel = CreateTestHotel(1);
        _context.hotel.Add(testHotel);
        _context.SaveChanges();

        // Act
        var result = await _controller.GetHotels();

        // Assert
        var hotels = (result.Value as List<Hotel>)!;
        var hotel = hotels[0];
        Assert.That(hotel.Name, Is.EqualTo("Test Hotel 1"));
        Assert.That(hotel.Category, Is.EqualTo("3-star"));
        Assert.That(hotel.Country, Is.EqualTo("Poland"));
        Assert.That(hotel.Email, Is.EqualTo("test1@example.com"));
    }

    [Test]
    public async Task GetHotels_ReturnsMultipleHotels()
    {
        // Arrange
        _context.hotel.AddRange(new List<Hotel>
        {
            CreateTestHotel(1),
            CreateTestHotel(2),
            CreateTestHotel(3)
        });
        _context.SaveChanges();

        // Act
        var result = await _controller.GetHotels();

        // Assert
        var hotels = (result.Value as List<Hotel>)!;
        Assert.That(hotels.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task GetHotels_LogsInformation()
    {
        // Act
        await _controller.GetHotels();

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Getting all Hotels")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    #endregion

    #region GetHotel Tests

    [Test]
    public async Task GetHotel_ReturnsHotel_WhenHotelExists()
    {
        // Arrange
        var testHotel = CreateTestHotel(1);
        _context.hotel.Add(testHotel);
        _context.SaveChanges();

        // Act
        var result = await _controller.GetHotel(1);

        // Assert
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var hotel = okResult!.Value as Hotel;
        Assert.That(hotel!.Id, Is.EqualTo(1));
        Assert.That(hotel.Name, Is.EqualTo("Test Hotel 1"));
    }

    [Test]
    public async Task GetHotel_ReturnsNotFound_WhenHotelDoesNotExist()
    {
        // Act
        var result = await _controller.GetHotel(999);

        // Assert
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateHotel Tests

    [Test]
    public async Task CreateHotel_CreatesHotel_WithValidData()
    {
        // Arrange
        var dto = CreateTestHotelDto();

        // Act
        var result = await _controller.CreateHotel(dto);

        // Assert
        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        var hotel = createdResult!.Value as Hotel;
        
        Assert.That(hotel!.Name, Is.EqualTo(dto.Name));
        Assert.That(hotel.Category, Is.EqualTo(dto.Category));
        Assert.That(hotel.Country, Is.EqualTo(dto.Country));
        
        // Verify hotel was saved to database
        var savedHotel = await _context.hotel.FirstOrDefaultAsync(h => h.Name == dto.Name);
        Assert.That(savedHotel, Is.Not.Null);
    }

    [Test]
    public async Task CreateHotel_ReturnsCreatedAtAction_WithCorrectRouteValues()
    {
        // Arrange
        var dto = CreateTestHotelDto();

        // Act
        var result = await _controller.CreateHotel(dto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        Assert.That(createdResult!.ActionName, Is.EqualTo(nameof(HotelController.GetHotels)));
        
        var hotel = createdResult.Value as Hotel;
        Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(hotel!.Id));
    }

    #endregion

    #region UpdateHotel Tests

    [Test]
    public async Task UpdateHotel_UpdatesHotel_WhenHotelExists()
    {
        // Arrange
        var testHotel = CreateTestHotel(1);
        _context.hotel.Add(testHotel);
        _context.SaveChanges();

        var dto = CreateTestHotelDto();
        dto.Name = "Updated Hotel Name";
        dto.Category = "5-star";

        // Act
        var result = await _controller.UpdateHotel(1, dto);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
        
        // Verify hotel was updated in database
        var updatedHotel = await _context.hotel.FindAsync(1);
        Assert.That(updatedHotel!.Name, Is.EqualTo("Updated Hotel Name"));
        Assert.That(updatedHotel.Category, Is.EqualTo("5-star"));
    }

    [Test]
    public async Task UpdateHotel_ReturnsNotFound_WhenHotelDoesNotExist()
    {
        // Arrange
        var dto = CreateTestHotelDto();

        // Act
        var result = await _controller.UpdateHotel(999, dto);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    [Test]
    public async Task UpdateHotel_UpdatesAllProperties()
    {
        // Arrange
        var testHotel = CreateTestHotel(1);
        _context.hotel.Add(testHotel);
        _context.SaveChanges();

        var dto = new CreateHotelDto
        {
            Name = "Updated Name",
            Category = "Updated Category",
            Country = "Updated Country",
            Address = "Updated Address",
            PostalCode = "Updated PostalCode",
            CheckInTime = new TimeOnly(15, 30),
            CheckOutTime = new TimeOnly(10, 30),
            PhoneNumber = "Updated Phone",
            Email = "updated@email.com",
            Description = "Updated Description"
        };

        // Act
        var result = await _controller.UpdateHotel(1, dto);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
        
        var updatedHotel = await _context.hotel.FindAsync(1);
        Assert.That(updatedHotel!.Name, Is.EqualTo(dto.Name));
        Assert.That(updatedHotel.Category, Is.EqualTo(dto.Category));
        Assert.That(updatedHotel.Country, Is.EqualTo(dto.Country));
        Assert.That(updatedHotel.Address, Is.EqualTo(dto.Address));
        Assert.That(updatedHotel.PostalCode, Is.EqualTo(dto.PostalCode));
        Assert.That(updatedHotel.CheckInTime, Is.EqualTo(dto.CheckInTime));
        Assert.That(updatedHotel.CheckOutTime, Is.EqualTo(dto.CheckOutTime));
        Assert.That(updatedHotel.PhoneNumber, Is.EqualTo(dto.PhoneNumber));
        Assert.That(updatedHotel.Email, Is.EqualTo(dto.Email));
        Assert.That(updatedHotel.Description, Is.EqualTo(dto.Description));
    }

    #endregion

    #region DeleteHotel Tests

    [Test]
    public async Task DeleteHotel_DeletesHotel_WhenHotelExists()
    {
        // Arrange
        var testHotel = CreateTestHotel(1);
        _context.hotel.Add(testHotel);
        _context.SaveChanges();

        // Act
        var result = await _controller.DeleteHotel(1);

        // Assert
        Assert.That(result, Is.TypeOf<NoContentResult>());
        
        // Verify hotel was deleted from database
        var deletedHotel = await _context.hotel.FindAsync(1);
        Assert.That(deletedHotel, Is.Null);
    }

    [Test]
    public async Task DeleteHotel_ReturnsNotFound_WhenHotelDoesNotExist()
    {

        // Act
        var result = await _controller.DeleteHotel(999);

        // Assert
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private Hotel CreateTestHotel(int id)
    {
        return new Hotel
        {
            Id = id,
            Name = $"Test Hotel {id}",
            Category = "3-star",
            Country = "Poland",
            Address = $"Main Street {id}",
            PostalCode = $"00-00{id}",
            CheckInTime = new TimeOnly(14, 0),
            CheckOutTime = new TimeOnly(11, 0),
            PhoneNumber = $"+4812345678{id}",
            Email = $"test{id}@example.com",
            Description = $"Test hotel {id}"
        };
    }

    private CreateHotelDto CreateTestHotelDto()
    {
        return new CreateHotelDto
        {
            Name = "Test Hotel DTO",
            Category = "4-star",
            Country = "Poland",
            Address = "DTO Street 1",
            PostalCode = "00-999",
            CheckInTime = new TimeOnly(15, 0),
            CheckOutTime = new TimeOnly(10, 0),
            PhoneNumber = "+48987654321",
            Email = "dto@example.com",
            Description = "Test hotel from DTO"
        };
    }

    #endregion
}