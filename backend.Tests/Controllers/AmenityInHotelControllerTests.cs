using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class AmenityInHotelControllerTests
{
    private AmenityInHotelController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "AmenityInHotelTestDb")
            .Options;

        _context = new AppDbContext(options);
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
            },
            new Hotel
            {
                Id = 2,
                Name = "Test Hotel 2",
                Category = "4-star",
                Country = "Germany",
                Address = "Second Street 2",
                PostalCode = "10-002",
                CheckInTime = new TimeOnly(15, 0),
                CheckOutTime = new TimeOnly(12, 0),
                PhoneNumber = "+49123456789",
                Email = "test2@example.com",
                Description = "Test hotel 2"
            }
        });
        _context.amenity_type.Add(new AmenityType
        {
            Id = 2,
            Name = "Test Amenity Type",
            Description = "desc"
        });
        _context.SaveChanges();
        _controller = new AmenityInHotelController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.amenity_in_hotel.RemoveRange(_context.amenity_in_hotel);
        _context.SaveChanges();
    }

    #region GetAmenitiesInHotel Tests

    [Test]
    public async Task GetAmenitiesInHotel_Returns0Amenities()
    {
        var result = await _controller.GetAmenitiesInHotel();
        var amenities = (result.Value as List<AmenityInHotel>)!;
        Assert.That(amenities.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetAmenitiesInHotel_Returns1Amenity()
    {
        var amenity = CreateTestAmenityInHotel(1);
        _context.amenity_in_hotel.Add(amenity);
        _context.SaveChanges();

        var result = await _controller.GetAmenitiesInHotel();
        var amenities = (result.Value as List<AmenityInHotel>)!;
        Assert.That(amenities.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetAmenityInHotel Tests

    [Test]
    public async Task GetAmenityInHotel_ReturnsAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityInHotel(1);
        _context.amenity_in_hotel.Add(amenity);
        _context.SaveChanges();

        var result = await _controller.GetAmenityInHotel(1);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var returnedAmenity = okResult!.Value as AmenityInHotel;
        Assert.That(returnedAmenity!.Id, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAmenityInHotel_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetAmenityInHotel(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateAmenityInHotel Tests

    [Test]
    public async Task CreateAmenityInHotel_CreatesAmenity_WithValidData()
    {
        var dto = CreateTestAmenityInHotelDto();

        var result = await _controller.CreateAmenityInHotel(dto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        var amenity = createdResult!.Value as AmenityInHotel;

        Assert.That(amenity!.HotelId, Is.EqualTo(dto.HotelId));
        Assert.That(amenity.AmenityTypeId, Is.EqualTo(dto.AmenityTypeId));
        Assert.That(amenity.Location, Is.EqualTo(dto.Location));

        var savedAmenity = await _context.amenity_in_hotel.FirstOrDefaultAsync(a => a.HotelId == dto.HotelId && a.AmenityTypeId == dto.AmenityTypeId);
        Assert.That(savedAmenity, Is.Not.Null);
    }

    #endregion

    #region UpdateAmenityInHotel Tests

    [Test]
    public async Task UpdateAmenityInHotel_UpdatesAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityInHotel(1);
        _context.amenity_in_hotel.Add(amenity);
        _context.SaveChanges();

        var dto = new CreateAmenityInHotelDto
        {
            HotelId = 2,
            AmenityTypeId = 3,
            Location = "Updated Location"
        };

        var result = await _controller.UpdateAmenityInHotel(1, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updatedAmenity = await _context.amenity_in_hotel.FindAsync(1);
        Assert.That(updatedAmenity!.HotelId, Is.EqualTo(dto.HotelId));
        Assert.That(updatedAmenity.AmenityTypeId, Is.EqualTo(dto.AmenityTypeId));
        Assert.That(updatedAmenity.Location, Is.EqualTo(dto.Location));
    }

    [Test]
    public async Task UpdateAmenityInHotel_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestAmenityInHotelDto();
        var result = await _controller.UpdateAmenityInHotel(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteAmenityInHotel Tests

    [Test]
    public async Task DeleteAmenityInHotel_DeletesAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityInHotel(1);
        _context.amenity_in_hotel.Add(amenity);
        _context.SaveChanges();

        var result = await _controller.DeleteAmenityInHotel(1);

        Assert.That(result, Is.TypeOf<NoContentResult>());
        var deletedAmenity = await _context.amenity_in_hotel.FindAsync(1);
        Assert.That(deletedAmenity, Is.Null);
    }

    [Test]
    public async Task DeleteAmenityInHotel_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteAmenityInHotel(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private AmenityInHotel CreateTestAmenityInHotel(int id)
    {
        return new AmenityInHotel
        {
            Id = id,
            HotelId = 1,
            AmenityTypeId = 2,
            Location = "Test Location"
        };
    }

    private CreateAmenityInHotelDto CreateTestAmenityInHotelDto()
    {
        return new CreateAmenityInHotelDto
        {
            HotelId = 1,
            AmenityTypeId = 2,
            Location = "Test Location"
        };
    }

    #endregion
}