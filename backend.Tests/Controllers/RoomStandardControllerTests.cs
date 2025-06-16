using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class RoomStandardControllerTests
{
    private RoomStandardController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "RoomStandardTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new RoomStandardController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.room_standard.RemoveRange(_context.room_standard);
        _context.SaveChanges();
    }

    #region GetRoomStandards Tests

    [Test]
    public async Task GetRoomStandards_Returns0Items()
    {
        var result = await _controller.GetRoomStandards();
        var standards = result.Value as List<RoomStandard>;
        Assert.That(standards, Is.Not.Null);
        Assert.That(standards!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetRoomStandards_Returns1Item()
    {
        await CreateRoomStandardInDb(CreateTestRoomStandardDto());

        var result = await _controller.GetRoomStandards();
        var standards = result.Value as List<RoomStandard>;
        Assert.That(standards, Is.Not.Null);
        Assert.That(standards!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetRoomStandard Tests

    [Test]
    public async Task GetRoomStandard_ReturnsItem_WhenExists()
    {
        var created = await CreateRoomStandardInDb(CreateTestRoomStandardDto());

        var result = await _controller.GetRoomStandard(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var standard = okResult!.Value as RoomStandard;
        Assert.That(standard, Is.Not.Null);
        Assert.That(standard!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetRoomStandard_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetRoomStandard(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateRoomStandard Tests

    [Test]
    public async Task CreateRoomStandard_CreatesItem_WithValidData()
    {
        var dto = CreateTestRoomStandardDto();

        var result = await _controller.CreateRoomStandard(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var standard = createdResult!.Value as RoomStandard;

        Assert.That(standard!.Name, Is.EqualTo(dto.Name));
        Assert.That(standard.Description, Is.EqualTo(dto.Description));

        var saved = await _context.room_standard.FirstOrDefaultAsync(i => i.Id == standard.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateRoomStandard Tests

    [Test]
    public async Task UpdateRoomStandard_UpdatesItem_WhenExists()
    {
        var created = await CreateRoomStandardInDb(CreateTestRoomStandardDto());

        var dto = new CreateRoomStandardDto
        {
            Name = "Updated Name",
            Description = "Updated Description"
        };

        var result = await _controller.UpdateRoomStandard(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.room_standard.FindAsync(created.Id);
        Assert.That(updated!.Name, Is.EqualTo(dto.Name));
        Assert.That(updated.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateRoomStandard_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestRoomStandardDto();
        var result = await _controller.UpdateRoomStandard(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteRoomStandard Tests

    [Test]
    public async Task DeleteRoomStandard_DeletesItem_WhenExists()
    {
        var created = await CreateRoomStandardInDb(CreateTestRoomStandardDto());

        var result = await _controller.DeleteRoomStandard(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.room_standard.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteRoomStandard_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteRoomStandard(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateRoomStandardDto CreateTestRoomStandardDto()
    {
        return new CreateRoomStandardDto
        {
            Name = "Standard",
            Description = "Standard description"
        };
    }

    private async Task<RoomStandard> CreateRoomStandardInDb(CreateRoomStandardDto dto)
    {
        var result = await _controller.CreateRoomStandard(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var standard = createdResult!.Value as RoomStandard;
        return standard!;
    }

    #endregion
}