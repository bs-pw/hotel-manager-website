using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class ExtrasTypeControllerTests
{
    private ExtrasTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ExtrasTypeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new ExtrasTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.extras_type.RemoveRange(_context.extras_type);
        _context.SaveChanges();
    }

    #region GetExtrasTypes Tests

    [Test]
    public async Task GetExtrasTypes_Returns0Items()
    {
        var result = await _controller.GetExtrasTypes();
        var types = result.Value as List<ExtrasType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetExtrasTypes_Returns1Item()
    {
        await CreateExtrasTypeInDb(CreateTestExtrasTypeDto());

        var result = await _controller.GetExtrasTypes();
        var types = result.Value as List<ExtrasType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetExtrasType Tests

    [Test]
    public async Task GetExtrasType_ReturnsItem_WhenExists()
    {
        var created = await CreateExtrasTypeInDb(CreateTestExtrasTypeDto());

        var result = await _controller.GetExtrasType(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var type = okResult!.Value as ExtrasType;
        Assert.That(type, Is.Not.Null);
        Assert.That(type!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetExtrasType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetExtrasType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateExtrasType Tests

    [Test]
    public async Task CreateExtrasType_CreatesItem_WithValidData()
    {
        var dto = CreateTestExtrasTypeDto();

        var result = await _controller.CreateExtrasType(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as ExtrasType;

        Assert.That(type!.Name, Is.EqualTo(dto.Name));
        Assert.That(type.Price, Is.EqualTo(dto.Price));
        Assert.That(type.Description, Is.EqualTo(dto.Description));

        var saved = await _context.extras_type.FirstOrDefaultAsync(i => i.Id == type.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateExtrasType Tests

    [Test]
    public async Task UpdateExtrasType_UpdatesItem_WhenExists()
    {
        var created = await CreateExtrasTypeInDb(CreateTestExtrasTypeDto());

        var dto = new CreateExtrasTypeDto
        {
            Name = "Updated Name",
            Price = 99.99m,
            Description = "Updated Description"
        };

        var result = await _controller.UpdateExtrasType(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.extras_type.FindAsync(created.Id);
        Assert.That(updated!.Name, Is.EqualTo(dto.Name));
        Assert.That(updated.Price, Is.EqualTo(dto.Price));
        Assert.That(updated.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateExtrasType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestExtrasTypeDto();
        var result = await _controller.UpdateExtrasType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteExtrasType Tests

    [Test]
    public async Task DeleteExtrasType_DeletesItem_WhenExists()
    {
        var created = await CreateExtrasTypeInDb(CreateTestExtrasTypeDto());

        var result = await _controller.DeleteExtrasType(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.extras_type.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteExtrasType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteExtrasType(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateExtrasTypeDto CreateTestExtrasTypeDto()
    {
        return new CreateExtrasTypeDto
        {
            Name = "Test Extras",
            Price = 10.50m,
            Description = "Test Description"
        };
    }

    private async Task<ExtrasType> CreateExtrasTypeInDb(CreateExtrasTypeDto dto)
    {
        var result = await _controller.CreateExtrasType(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as ExtrasType;
        return type!;
    }

    #endregion
}