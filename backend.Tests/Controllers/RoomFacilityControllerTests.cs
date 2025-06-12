using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class RoomFacilityControllerTests
{
    private RoomFacilityController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RoomFacilityTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności
        _context.facility_type.Add(new FacilityType { Id = 1, Name = "WiFi", Description = "Wireless Internet" });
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

        _controller = new RoomFacilityController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.room_facility.RemoveRange(_context.room_facility);
        _context.SaveChanges();
    }

    #region GetRoomFacilities Tests

    [Test]
    public async Task GetRoomFacilities_Returns0Items()
    {
        var result = await _controller.GetRoomFacilities();
        var facilities = result.Value as List<RoomFacility>;
        Assert.That(facilities, Is.Not.Null);
        Assert.That(facilities!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRoomFacilities_Returns1Item()
    {
        await CreateRoomFacilityInDb(CreateTestRoomFacilityDto());

        var result = await _controller.GetRoomFacilities();
        var facilities = result.Value as List<RoomFacility>;
        Assert.That(facilities, Is.Not.Null);
        Assert.That(facilities!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetRoomFacility Tests

    [Test]
    public async Task GetRoomFacility_ReturnsItem_WhenExists()
    {
        var created = await CreateRoomFacilityInDb(CreateTestRoomFacilityDto());

        var result = await _controller.GetRoomFacility(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var facility = okResult!.Value as RoomFacility;
        Assert.That(facility, Is.Not.Null);
        Assert.That(facility!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetRoomFacility_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetRoomFacility(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateRoomFacility Tests

    [Test]
    public async Task CreateRoomFacility_CreatesItem_WithValidData()
    {
        var dto = CreateTestRoomFacilityDto();

        var result = await _controller.CreateRoomFacility(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var facility = createdResult!.Value as RoomFacility;

        Assert.That(facility!.FacilityTypeId, Is.EqualTo(dto.FacilityTypeId));
        Assert.That(facility.RoomTypeId, Is.EqualTo(dto.RoomTypeId));
        Assert.That(facility.Quantity, Is.EqualTo(dto.Quantity));

        var saved = await _context.room_facility.FirstOrDefaultAsync(i => i.Id == facility.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateRoomFacility Tests

    [Test]
    public async Task UpdateRoomFacility_UpdatesItem_WhenExists()
    {
        var created = await CreateRoomFacilityInDb(CreateTestRoomFacilityDto());

        var dto = new CreateRoomFacilityDto
        {
            FacilityTypeId = 1,
            RoomTypeId = 1,
            Quantity = 5
        };

        var result = await _controller.UpdateRoomFacility(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.room_facility.FindAsync(created.Id);
        Assert.That(updated!.Quantity, Is.EqualTo(dto.Quantity));
    }

    [Test]
    public async Task UpdateRoomFacility_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestRoomFacilityDto();
        var result = await _controller.UpdateRoomFacility(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteRoomFacility Tests

    [Test]
    public async Task DeleteRoomFacility_DeletesItem_WhenExists()
    {
        var created = await CreateRoomFacilityInDb(CreateTestRoomFacilityDto());

        var result = await _controller.DeleteRoomFacility(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.room_facility.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteRoomFacility_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteRoomFacility(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateRoomFacilityDto CreateTestRoomFacilityDto()
    {
        return new CreateRoomFacilityDto
        {
            FacilityTypeId = 1,
            RoomTypeId = 1,
            Quantity = 2
        };
    }

    private async Task<RoomFacility> CreateRoomFacilityInDb(CreateRoomFacilityDto dto)
    {
        var result = await _controller.CreateRoomFacility(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var facility = createdResult!.Value as RoomFacility;
        return facility!;
    }

    #endregion
}