using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class GuestHistoryControllerTests
{
    private GuestHistoryController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "GuestHistoryTestDb")
            .Options;

        _context = new AppDbContext(options);

        _context.client_t.Add(new Client { Id = 1, PreferredLanguageId = 1 });
        _context.room_standard.Add(new RoomStandard { Id = 1, Name = "Standard", Description = "Standard room" });
        _context.hotel.Add(new Hotel { Id = 1, Name = "Test Hotel", Category = "3-star", Country = "PL", Address = "ul. Testowa 1", PostalCode = "00-000", CheckInTime = new TimeOnly(14,0), CheckOutTime = new TimeOnly(11,0), PhoneNumber = "123", Email = "test@test.pl", Description = "" });
        _context.room_type.Add(new RoomType { Id = 1, HotelId = 1, Capacity = 2, Name = "Standard", RoomStandardId = 1 });
        _context.SaveChanges();

        _controller = new GuestHistoryController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.guest_history.RemoveRange(_context.guest_history);
        _context.SaveChanges();
    }

    #region GetGuestHistories Tests

    [Test]
    public async Task GetGuestHistories_Returns0Items()
    {
        var result = await _controller.GetGuestHistories();
        Assert.That(result.Value, Is.Not.Null);
        Assert.That((result.Value as List<GuestHistory>)!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetGuestHistories_Returns1Item()
    {
        await CreateGuestHistoryInDb(CreateTestGuestHistoryDto());

        var result = await _controller.GetGuestHistories();
        Assert.That(result.Value, Is.Not.Null);
        Assert.That((result.Value as List<GuestHistory>)!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetGuestHistory Tests

    [Test]
    public async Task GetGuestHistory_ReturnsItem_WhenExists()
    {
        var created = await CreateGuestHistoryInDb(CreateTestGuestHistoryDto());

        var result = await _controller.GetGuestHistory((int)created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var history = okResult!.Value as GuestHistory;
        Assert.That(history, Is.Not.Null);
        Assert.That(history!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetGuestHistory_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetGuestHistory(999L);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateGuestHistory Tests

    [Test]
    public async Task CreateGuestHistory_CreatesItem_WithValidData()
    {
        var dto = CreateTestGuestHistoryDto();

        var result = await _controller.CreateGuestHistory(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var history = createdResult!.Value as GuestHistory;

        Assert.That(history!.RoomId, Is.EqualTo(dto.RoomId));
        Assert.That(history.PersonClientId, Is.EqualTo(dto.PersonClientId));
        Assert.That(history.RoomTypeId, Is.EqualTo(dto.RoomTypeId));
        Assert.That(history.CheckInDate, Is.EqualTo(dto.CheckInDate));
        Assert.That(history.CheckOutDate, Is.EqualTo(dto.CheckOutDate));

        var saved = await _context.guest_history.FirstOrDefaultAsync(i => i.Id == history.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateGuestHistory Tests

    [Test]
    public async Task UpdateGuestHistory_UpdatesItem_WhenExists()
    {
        var created = await CreateGuestHistoryInDb(CreateTestGuestHistoryDto());

        var dto = new CreateGuestHistoryDto
        {
            RoomId = "202",
            PersonClientId = 1,
            RoomTypeId = 1,
            CheckInDate = new DateTime(2025, 7, 1),
            CheckOutDate = new DateTime(2025, 7, 10)
        };

        var result = await _controller.UpdateGuestHistory((int)created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.guest_history.FindAsync(created.Id);
        Assert.Multiple(() =>
        {
            Assert.That(updated!.RoomId, Is.EqualTo(dto.RoomId));
            Assert.That(updated.PersonClientId, Is.EqualTo(dto.PersonClientId));
            Assert.That(updated.RoomTypeId, Is.EqualTo(dto.RoomTypeId));
            Assert.That(updated.CheckInDate, Is.EqualTo(dto.CheckInDate));
            Assert.That(updated.CheckOutDate, Is.EqualTo(dto.CheckOutDate));
        });
    }

    [Test]
    public async Task UpdateGuestHistory_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestGuestHistoryDto();
        var result = await _controller.UpdateGuestHistory(999L, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteGuestHistory Tests

    [Test]
    public async Task DeleteGuestHistory_DeletesItem_WhenExists()
    {
        var created = await CreateGuestHistoryInDb(CreateTestGuestHistoryDto());

        var result = await _controller.DeleteGuestHistory((int)created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.guest_history.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteGuestHistory_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteGuestHistory(999L);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateGuestHistoryDto CreateTestGuestHistoryDto()
    {
        return new CreateGuestHistoryDto
        {
            RoomId = "101",
            PersonClientId = 1,
            RoomTypeId = 1,
            CheckInDate = new DateTime(2025, 6, 11),
            CheckOutDate = new DateTime(2025, 6, 15)
        };
    }

    private async Task<GuestHistory> CreateGuestHistoryInDb(CreateGuestHistoryDto dto)
    {
        var result = await _controller.CreateGuestHistory(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var history = createdResult!.Value as GuestHistory;
        return history!;
    }

    #endregion
}