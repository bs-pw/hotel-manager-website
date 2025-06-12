using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class ReservationStateChronologyControllerTests
{
    private ReservationStateChronologyController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ReservationStateChronologyTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności
        _context.reservation_state.Add(new ReservationState { StateId = 1, Name = "Confirmed" });
        _context.reservation.Add(new Reservation
        {
            Id = 1,
            ClientId = 1,
            TotalPrice = 100,
            StartDate = new DateTime(2025, 6, 1),
            EndDate = new DateTime(2025, 6, 10),
            NumberOfGuests = 2
        });
        _context.SaveChanges();

        _controller = new ReservationStateChronologyController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.reservation_state_chronology.RemoveRange(_context.reservation_state_chronology);
        _context.SaveChanges();
    }

    #region GetReservationStateChronologies Tests

    [Test]
    public async Task GetReservationStateChronologies_Returns0Items()
    {
        var result = await _controller.GetReservationStateChronologies();
        var chronologies = result.Value as List<ReservationStateChronology>;
        Assert.That(chronologies, Is.Not.Null);
        Assert.That(chronologies!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetReservationStateChronologies_Returns1Item()
    {
        await CreateChronologyInDb(CreateTestChronologyDto());

        var result = await _controller.GetReservationStateChronologies();
        var chronologies = result.Value as List<ReservationStateChronology>;
        Assert.That(chronologies, Is.Not.Null);
        Assert.That(chronologies!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetReservationStateChronology Tests

    [Test]
    public async Task GetReservationStateChronology_ReturnsItem_WhenExists()
    {
        var created = await CreateChronologyInDb(CreateTestChronologyDto());

        var result = await _controller.GetReservationStateChronology(created.ChronologyId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var chronology = okResult!.Value as ReservationStateChronology;
        Assert.That(chronology, Is.Not.Null);
        Assert.That(chronology!.ChronologyId, Is.EqualTo(created.ChronologyId));
        Assert.That(chronology.ReservationReservationId, Is.EqualTo(created.ReservationReservationId));
    }

    [Test]
    public async Task GetReservationStateChronology_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetReservationStateChronology(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateReservationStateChronology Tests

    [Test]
    public async Task CreateReservationStateChronology_CreatesItem_WithValidData()
    {
        var dto = CreateTestChronologyDto();

        var result = await _controller.CreateReservationStateChronology(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var chronology = createdResult!.Value as ReservationStateChronology;

        Assert.That(chronology!.ReservationReservationId, Is.EqualTo(dto.ReservationReservationId));
        Assert.That(chronology.ReservationStateStateId, Is.EqualTo(dto.ReservationStateStateId));
        Assert.That(chronology.Date, Is.EqualTo(dto.Date));

        var saved = await _context.reservation_state_chronology
            .FirstOrDefaultAsync(i => i.ChronologyId == chronology.ChronologyId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateReservationStateChronology Tests

    [Test]
    public async Task UpdateReservationStateChronology_UpdatesItem_WhenExists()
    {
        var created = await CreateChronologyInDb(CreateTestChronologyDto());

        var dto = new CreateReservationStateChronologyDto
        {
            ReservationReservationId = created.ReservationReservationId,
            ReservationStateStateId = 1,
            Date = new DateTime(2025, 7, 1)
        };

        var result = await _controller.UpdateReservationStateChronology(created.ChronologyId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.reservation_state_chronology
            .FirstOrDefaultAsync(i => i.ChronologyId == created.ChronologyId);
        Assert.That(updated!.Date, Is.EqualTo(dto.Date));
    }

    [Test]
    public async Task UpdateReservationStateChronology_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestChronologyDto();
        var result = await _controller.UpdateReservationStateChronology(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteReservationStateChronology Tests

    [Test]
    public async Task DeleteReservationStateChronology_DeletesItem_WhenExists()
    {
        var created = await CreateChronologyInDb(CreateTestChronologyDto());

        var result = await _controller.DeleteReservationStateChronology(created.ChronologyId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.reservation_state_chronology
            .FirstOrDefaultAsync(i => i.ChronologyId == created.ChronologyId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteReservationStateChronology_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteReservationStateChronology(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateReservationStateChronologyDto CreateTestChronologyDto()
    {
        return new CreateReservationStateChronologyDto
        {
            ReservationReservationId = 1,
            ReservationStateStateId = 1,
            Date = new DateTime(2025, 6, 1)
        };
    }

    private async Task<ReservationStateChronology> CreateChronologyInDb(CreateReservationStateChronologyDto dto)
    {
        var result = await _controller.CreateReservationStateChronology(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var chronology = createdResult!.Value as ReservationStateChronology;
        return chronology!;
    }

    #endregion
}