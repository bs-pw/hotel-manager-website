using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class ReservationStateControllerTests
{
    private ReservationStateController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ReservationStateTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new ReservationStateController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.reservation_state.RemoveRange(_context.reservation_state);
        _context.SaveChanges();
    }

    #region GetReservationStates Tests

    [Test]
    public async Task GetReservationStates_Returns0Items()
    {
        var result = await _controller.GetReservationStates();
        var states = result.Value as List<ReservationState>;
        Assert.That(states, Is.Not.Null);
        Assert.That(states!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetReservationStates_Returns1Item()
    {
        await CreateReservationStateInDb(CreateTestReservationStateDto());

        var result = await _controller.GetReservationStates();
        var states = result.Value as List<ReservationState>;
        Assert.That(states, Is.Not.Null);
        Assert.That(states!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetReservationState Tests

    [Test]
    public async Task GetReservationState_ReturnsItem_WhenExists()
    {
        var created = await CreateReservationStateInDb(CreateTestReservationStateDto());

        var result = await _controller.GetReservationState(created.StateId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var state = okResult!.Value as ReservationState;
        Assert.That(state, Is.Not.Null);
        Assert.That(state!.StateId, Is.EqualTo(created.StateId));
    }

    [Test]
    public async Task GetReservationState_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetReservationState(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateReservationState Tests

    [Test]
    public async Task CreateReservationState_CreatesItem_WithValidData()
    {
        var dto = CreateTestReservationStateDto();

        var result = await _controller.CreateReservationState(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var state = createdResult!.Value as ReservationState;

        Assert.That(state!.Name, Is.EqualTo(dto.Name));

        var saved = await _context.reservation_state.FirstOrDefaultAsync(i => i.StateId == state.StateId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateReservationState Tests

    [Test]
    public async Task UpdateReservationState_UpdatesItem_WhenExists()
    {
        var created = await CreateReservationStateInDb(CreateTestReservationStateDto());

        var dto = new CreateReservationStateDto
        {
            Name = "Updated State"
        };

        var result = await _controller.UpdateReservationState(created.StateId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.reservation_state.FindAsync(created.StateId);
        Assert.That(updated!.Name, Is.EqualTo(dto.Name));
    }

    [Test]
    public async Task UpdateReservationState_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestReservationStateDto();
        var result = await _controller.UpdateReservationState(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteReservationState Tests

    [Test]
    public async Task DeleteReservationState_DeletesItem_WhenExists()
    {
        var created = await CreateReservationStateInDb(CreateTestReservationStateDto());

        var result = await _controller.DeleteReservationState(created.StateId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.reservation_state.FindAsync(created.StateId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteReservationState_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteReservationState(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateReservationStateDto CreateTestReservationStateDto()
    {
        return new CreateReservationStateDto
        {
            Name = "Test State"
        };
    }

    private async Task<ReservationState> CreateReservationStateInDb(CreateReservationStateDto dto)
    {
        var result = await _controller.CreateReservationState(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var state = createdResult!.Value as ReservationState;
        return state!;
    }

    #endregion
}