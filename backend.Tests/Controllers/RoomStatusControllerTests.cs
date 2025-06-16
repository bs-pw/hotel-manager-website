using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class RoomStatusControllerTests
{
    private RoomStatusController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RoomStatusTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new RoomStatusController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.room_status.RemoveRange(_context.room_status);
        _context.SaveChanges();
    }

    #region GetRoomStatuses Tests

    [Test]
    public async Task GetRoomStatuses_Returns0Items()
    {
        var result = await _controller.GetRoomStatuses();
        var statuses = result.Value as List<RoomStatus>;
        Assert.That(statuses, Is.Not.Null);
        Assert.That(statuses!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRoomStatuses_Returns1Item()
    {
        await CreateRoomStatusInDb(CreateTestRoomStatusDto());

        var result = await _controller.GetRoomStatuses();
        var statuses = result.Value as List<RoomStatus>;
        Assert.That(statuses, Is.Not.Null);
        Assert.That(statuses!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetRoomStatus Tests

    [Test]
    public async Task GetRoomStatus_ReturnsItem_WhenExists()
    {
        var created = await CreateRoomStatusInDb(CreateTestRoomStatusDto());

        var result = await _controller.GetRoomStatus(created.StatusId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var status = okResult!.Value as RoomStatus;
        Assert.That(status, Is.Not.Null);
        Assert.That(status!.StatusId, Is.EqualTo(created.StatusId));
    }

    [Test]
    public async Task GetRoomStatus_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetRoomStatus(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateRoomStatus Tests

    [Test]
    public async Task CreateRoomStatus_CreatesItem_WithValidData()
    {
        var dto = CreateTestRoomStatusDto();

        var result = await _controller.CreateRoomStatus(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var status = createdResult!.Value as RoomStatus;

        Assert.That(status!.StatusName, Is.EqualTo(dto.StatusName));
        Assert.That(status.Description, Is.EqualTo(dto.Description));

        var saved = await _context.room_status.FirstOrDefaultAsync(i => i.StatusId == status.StatusId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateRoomStatus Tests

    [Test]
    public async Task UpdateRoomStatus_UpdatesItem_WhenExists()
    {
        var created = await CreateRoomStatusInDb(CreateTestRoomStatusDto());

        var dto = new CreateRoomStatusDto
        {
            StatusName = "Updated Name",
            Description = "Updated Description"
        };

        var result = await _controller.UpdateRoomStatus(created.StatusId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.room_status.FindAsync(created.StatusId);
        Assert.That(updated!.StatusName, Is.EqualTo(dto.StatusName));
        Assert.That(updated.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateRoomStatus_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestRoomStatusDto();
        var result = await _controller.UpdateRoomStatus(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteRoomStatus Tests

    [Test]
    public async Task DeleteRoomStatus_DeletesItem_WhenExists()
    {
        var created = await CreateRoomStatusInDb(CreateTestRoomStatusDto());

        var result = await _controller.DeleteRoomStatus(created.StatusId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.room_status.FindAsync(created.StatusId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteRoomStatus_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteRoomStatus(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateRoomStatusDto CreateTestRoomStatusDto()
    {
        return new CreateRoomStatusDto
        {
            StatusName = "Available",
            Description = "Room is available"
        };
    }

    private async Task<RoomStatus> CreateRoomStatusInDb(CreateRoomStatusDto dto)
    {
        var result = await _controller.CreateRoomStatus(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var status = createdResult!.Value as RoomStatus;
        return status!;
    }

    #endregion
}