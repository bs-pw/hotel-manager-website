using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class RoomTypeControllerTests
{
    private RoomTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RoomTypeTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności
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
        _context.room_standard.Add(new RoomStandard { Id = 1, Name = "Standard", Description = "Standard room" });
        _context.SaveChanges();

        _controller = new RoomTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.room_type.RemoveRange(_context.room_type);
        _context.SaveChanges();
    }

    #region GetRoomTypes Tests

    [Test]
    public async Task GetRoomTypes_Returns0Items()
    {
        var result = await _controller.GetRoomTypes();
        var types = result.Value as List<RoomType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRoomTypes_Returns1Item()
    {
        await CreateRoomTypeInDb(CreateTestRoomTypeDto());

        var result = await _controller.GetRoomTypes();
        var types = result.Value as List<RoomType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetRoomType Tests

    [Test]
    public async Task GetRoomType_ReturnsItem_WhenExists()
    {
        var created = await CreateRoomTypeInDb(CreateTestRoomTypeDto());

        var result = await _controller.GetRoomType(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var type = okResult!.Value as RoomType;
        Assert.That(type, Is.Not.Null);
        Assert.That(type!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetRoomType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetRoomType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateRoomType Tests

    [Test]
    public async Task CreateRoomType_CreatesItem_WithValidData()
    {
        var dto = CreateTestRoomTypeDto();

        var result = await _controller.CreateRoomType(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as RoomType;

        Assert.That(type!.HotelId, Is.EqualTo(dto.HotelId));
        Assert.That(type.Capacity, Is.EqualTo(dto.Capacity));
        Assert.That(type.Name, Is.EqualTo(dto.Name));
        Assert.That(type.RoomStandardId, Is.EqualTo(dto.RoomStandardId));

        var saved = await _context.room_type.FirstOrDefaultAsync(i => i.Id == type.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateRoomType Tests

    [Test]
    public async Task UpdateRoomType_UpdatesItem_WhenExists()
    {
        var created = await CreateRoomTypeInDb(CreateTestRoomTypeDto());

        var dto = new CreateRoomTypeDto
        {
            HotelId = 1,
            Capacity = 4,
            Name = "Updated Name",
            RoomStandardId = 1
        };

        var result = await _controller.UpdateRoomType(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.room_type.FindAsync(created.Id);
        Assert.That(updated!.Capacity, Is.EqualTo(dto.Capacity));
        Assert.That(updated.Name, Is.EqualTo(dto.Name));
    }

    [Test]
    public async Task UpdateRoomType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestRoomTypeDto();
        var result = await _controller.UpdateRoomType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteRoomType Tests

    [Test]
    public async Task DeleteRoomType_DeletesItem_WhenExists()
    {
        var created = await CreateRoomTypeInDb(CreateTestRoomTypeDto());

        var result = await _controller.DeleteRoomType(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.room_type.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteRoomType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteRoomType(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateRoomTypeDto CreateTestRoomTypeDto()
    {
        return new CreateRoomTypeDto
        {
            HotelId = 1,
            Capacity = 2,
            Name = "Standard",
            RoomStandardId = 1
        };
    }

    private async Task<RoomType> CreateRoomTypeInDb(CreateRoomTypeDto dto)
    {
        var result = await _controller.CreateRoomType(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as RoomType;
        return type!;
    }

    #endregion
}