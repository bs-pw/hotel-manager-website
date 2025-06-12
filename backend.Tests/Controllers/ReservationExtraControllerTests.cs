using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class ReservationExtraControllerTests
{
    private ReservationsExtraController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ReservationsExtraTestDb")
            .Options;

        _context = new AppDbContext(options);

        _context.client_t.Add(new Client { Id = 1, PreferredLanguageId = 1 });
        _context.reservation.Add(new Reservation
        {
            Id = 1,
            ClientId = 1,
            TotalPrice = 100,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 10),
            NumberOfGuests = 2
        });
        _context.extras_type.Add(new ExtrasType { Id = 1, Name = "Breakfast", Price = 20, Description = "Breakfast" });
        _context.SaveChanges();

        _controller = new ReservationsExtraController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.reservations_extra.RemoveRange(_context.reservations_extra);
        _context.SaveChanges();
    }

    #region GetReservationExtras Tests

    [Test]
    public async Task GetReservationExtras_Returns0Items()
    {
        var result = await _controller.GetReservationExtras();
        var extras = result.Value as List<ReservationsExtra>;
        Assert.That(extras, Is.Not.Null);
        Assert.That(extras!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetReservationExtras_Returns1Item()
    {
        await CreateReservationsExtraInDb(CreateTestReservationsExtraDto());

        var result = await _controller.GetReservationExtras();
        var extras = result.Value as List<ReservationsExtra>;
        Assert.That(extras, Is.Not.Null);
        Assert.That(extras!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetReservationsExtra Tests

    [Test]
    public async Task GetReservationsExtra_ReturnsItem_WhenExists()
    {
        var created = await CreateReservationsExtraInDb(CreateTestReservationsExtraDto());

        var result = await _controller.GetReservationsExtra(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var extra = okResult!.Value as ReservationsExtra;
        Assert.That(extra, Is.Not.Null);
        Assert.That(extra!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetReservationsExtra_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetReservationsExtra(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateReservationsExtra Tests

    [Test]
    public async Task CreateReservationsExtra_CreatesItem_WithValidData()
    {
        var dto = CreateTestReservationsExtraDto();

        var result = await _controller.CreateReservationsExtra(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var extra = createdResult!.Value as ReservationsExtra;

        Assert.That(extra!.ReservationId, Is.EqualTo(dto.ReservationId));
        Assert.That(extra.ExtrasTypeId, Is.EqualTo(dto.ExtrasTypeId));
        Assert.That(extra.Amount, Is.EqualTo(dto.Amount));

        var saved = await _context.reservations_extra.FirstOrDefaultAsync(i => i.Id == extra.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateReservationExtra Tests

    [Test]
    public async Task UpdateReservationExtra_UpdatesItem_WhenExists()
    {
        var created = await CreateReservationsExtraInDb(CreateTestReservationsExtraDto());

        var dto = new CreateReservationsExtraDto
        {
            ReservationId = 1,
            ExtrasTypeId = 1,
            Amount = 5
        };

        var result = await _controller.UpdateReservationExtra(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.reservations_extra.FindAsync(created.Id);
        Assert.That(updated!.Amount, Is.EqualTo(dto.Amount));
    }

    [Test]
    public async Task UpdateReservationExtra_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestReservationsExtraDto();
        var result = await _controller.UpdateReservationExtra(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteReservationsExtra Tests

    [Test]
    public async Task DeleteReservationsExtra_DeletesItem_WhenExists()
    {
        var created = await CreateReservationsExtraInDb(CreateTestReservationsExtraDto());

        var result = await _controller.DeleteReservationsExtra(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.reservations_extra.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteReservationsExtra_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteReservationsExtra(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateReservationsExtraDto CreateTestReservationsExtraDto()
    {
        return new CreateReservationsExtraDto
        {
            ReservationId = 1,
            ExtrasTypeId = 1,
            Amount = 2
        };
    }

    private async Task<ReservationsExtra> CreateReservationsExtraInDb(CreateReservationsExtraDto dto)
    {
        var result = await _controller.CreateReservationsExtra(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var extra = createdResult!.Value as ReservationsExtra;
        return extra!;
    }

    #endregion
}