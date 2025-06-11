using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class FacilityTypeControllerTests
{
    private FacilityTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "FacilityTypeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new FacilityTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.facility_type.RemoveRange(_context.facility_type);
        _context.SaveChanges();
    }

    #region GetFacilityTypes Tests

    [Test]
    public async Task GetFacilityTypes_Returns0Items()
    {
        var result = await _controller.GetFacilityTypes();
        var types = result.Value as List<FacilityType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetFacilityTypes_Returns1Item()
    {
        await CreateFacilityTypeInDb(CreateTestFacilityTypeDto());

        var result = await _controller.GetFacilityTypes();
        var types = result.Value as List<FacilityType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetFacilityType Tests

    [Test]
    public async Task GetFacilityType_ReturnsItem_WhenExists()
    {
        var created = await CreateFacilityTypeInDb(CreateTestFacilityTypeDto());

        var result = await _controller.GetFacilityType(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var type = okResult!.Value as FacilityType;
        Assert.That(type, Is.Not.Null);
        Assert.That(type!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetFacilityType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetFacilityType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateFacilityType Tests

    [Test]
    public async Task CreateFacilityType_CreatesItem_WithValidData()
    {
        var dto = CreateTestFacilityTypeDto();

        var result = await _controller.CreateFacilityType(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as FacilityType;

        Assert.That(type!.Name, Is.EqualTo(dto.Name));
        Assert.That(type.Description, Is.EqualTo(dto.Description));

        var saved = await _context.facility_type.FirstOrDefaultAsync(i => i.Id == type.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateFacilityType Tests

    [Test]
    public async Task UpdateFacilityType_UpdatesItem_WhenExists()
    {
        var created = await CreateFacilityTypeInDb(CreateTestFacilityTypeDto());

        var dto = new CreateFacilityTypeDto
        {
            Name = "Updated Name",
            Description = "Updated Description"
        };

        var result = await _controller.UpdateFacilityType(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.facility_type.FindAsync(created.Id);
        Assert.That(updated!.Name, Is.EqualTo(dto.Name));
        Assert.That(updated.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateFacilityType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestFacilityTypeDto();
        var result = await _controller.UpdateFacilityType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteFacilityType Tests

    [Test]
    public async Task DeleteFacilityType_DeletesItem_WhenExists()
    {
        var created = await CreateFacilityTypeInDb(CreateTestFacilityTypeDto());

        var result = await _controller.DeleteFacilityType(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.facility_type.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteFacilityType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteFacilityType(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateFacilityTypeDto CreateTestFacilityTypeDto()
    {
        return new CreateFacilityTypeDto
        {
            Name = "Test Facility",
            Description = "Test Description"
        };
    }

    private async Task<FacilityType> CreateFacilityTypeInDb(CreateFacilityTypeDto dto)
    {
        var result = await _controller.CreateFacilityType(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as FacilityType;
        return type!;
    }

    #endregion
}