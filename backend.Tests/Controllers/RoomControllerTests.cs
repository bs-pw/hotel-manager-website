using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

[TestFixture]
public class RoomControllerTests
{
    private RoomController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RoomTestDb")
            .Options;

        _context = new AppDbContext(options);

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
        _context.room_status.Add(new RoomStatus { StatusId = 1, StatusName = "Available" });
        _context.SaveChanges();

        _controller = new RoomController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.room.RemoveRange(_context.room);
        _context.SaveChanges();
    }

    #region GetRooms Tests

    [Test]
    public async Task GetRooms_Returns0Rooms()
    {
        var result = await _controller.GetRooms();
        var rooms = result.Value as List<Room>;
        Assert.That(rooms, Is.Not.Null);
        Assert.That(rooms!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRooms_Returns1Room()
    {
        await CreateRoomInDb(CreateTestRoomDto());

        var result = await _controller.GetRooms();
        var rooms = result.Value as List<Room>;
        Assert.That(rooms, Is.Not.Null);
        Assert.That(rooms!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetRoom Tests

    [Test]
    public async Task GetRoom_ReturnsRoom_WhenExists()
    {
        var created = await CreateRoomInDb(CreateTestRoomDto());

        var result = await _controller.GetRoom(created.Id, created.RoomTypeId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var room = okResult!.Value as Room;
        Assert.That(room, Is.Not.Null);
        Assert.That(room!.Id, Is.EqualTo(created.Id));
        Assert.That(room.RoomTypeId, Is.EqualTo(created.RoomTypeId));
    }

    [Test]
    public async Task GetRoom_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetRoom("not-exist", 999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region GetRoomsByHotel Tests

    [Test]
    public async Task GetRoomsByHotel_ReturnsRooms_WhenExists()
    {
        await CreateRoomInDb(CreateTestRoomDto());

        var result = await _controller.GetRoomsByHotel("1");
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var rooms = okResult!.Value as List<Room>;
        Assert.That(rooms, Is.Not.Null);
        Assert.That(rooms!.Count, Is.EqualTo(1));
    }
    [Test]
    public async Task GetRoomsByHotel_ReturnsEmptyList_WhenNoRooms()
    {
        var result = await _controller.GetRoomsByHotel("999");
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var rooms = okResult!.Value as List<Room>;
        Assert.That(rooms, Is.Not.Null);
        Assert.That(rooms!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRoomsByHotel_ReturnsBadRequest_WhenInvalidHotelId()
    {
        var result = await _controller.GetRoomsByHotel("abc");
        Assert.That(result.Result, Is.TypeOf<BadRequestObjectResult>());
    }

    #endregion

    #region CreateRoom Tests

    [Test]
    public async Task CreateRoom_CreatesRoom_WithValidData()
    {
        var dto = CreateTestRoomDto();

        var result = await _controller.CreateRoom(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var room = createdResult!.Value as Room;

        Assert.That(room!.Id, Is.EqualTo(dto.Id));
        Assert.That(room.RoomStatusId, Is.EqualTo(dto.RoomStatusId));
        Assert.That(room.RoomTypeId, Is.EqualTo(dto.RoomTypeId));
        Assert.That(room.FloorNumber, Is.EqualTo(dto.FloorNumber));

        var saved = await _context.room.FirstOrDefaultAsync(i => i.Id == room.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateRoom Tests

    [Test]
    public async Task UpdateRoom_UpdatesRoom_WhenExists()
    {
        var created = await CreateRoomInDb(CreateTestRoomDto());

        var dto = new CreateRoomDto
        {
            Id = created.Id,
            RoomStatusId = 1,
            RoomTypeId = created.RoomTypeId,
            FloorNumber = 5
        };

        var result = await _controller.UpdateRoom(created.Id, created.RoomTypeId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.room.FirstOrDefaultAsync(r => r.Id == created.Id && r.RoomTypeId == created.RoomTypeId);
        Assert.That(updated!.FloorNumber, Is.EqualTo(dto.FloorNumber));
    }

    [Test]
    public async Task UpdateRoom_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestRoomDto();
        var result = await _controller.UpdateRoom("not-exist", 999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteRoom Tests

    [Test]
    public async Task DeleteRoom_DeletesRoom_WhenExists()
    {
        var created = await CreateRoomInDb(CreateTestRoomDto());

        var result = await _controller.DeleteRoom(created.Id, created.RoomTypeId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.room.FirstOrDefaultAsync(r => r.Id == created.Id && r.RoomTypeId == created.RoomTypeId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteRoom_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteRoom("not-exist", 999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateRoomDto CreateTestRoomDto()
    {
        return new CreateRoomDto
        {
            Id = "101",
            RoomStatusId = 1,
            RoomTypeId = 1,
            FloorNumber = 1
        };
    }

    private async Task<Room> CreateRoomInDb(CreateRoomDto dto)
    {
        var result = await _controller.CreateRoom(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var room = createdResult!.Value as Room;
        return room!;
    }

    #endregion
}