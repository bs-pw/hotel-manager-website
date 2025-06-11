using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class ContactInformationTypeControllerTests
{
    private ContactInformationTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ContactInformationTypeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new ContactInformationTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.contact_information_type.RemoveRange(_context.contact_information_type);
        _context.SaveChanges();
    }

    #region GetContactInformationTypes Tests

    [Test]
    public async Task GetContactInformationTypes_Returns0Items()
    {
        var result = await _controller.GetContactInformationTypes();
        var types = result.Value as List<ContactInformationType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetContactInformationTypes_Returns1Item()
    {
        await CreateContactInformationTypeInDb(CreateTestContactInformationTypeDto());

        var result = await _controller.GetContactInformationTypes();
        var types = result.Value as List<ContactInformationType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetContactInformationType Tests

    [Test]
    public async Task GetContactInformationType_ReturnsItem_WhenExists()
    {
        var created = await CreateContactInformationTypeInDb(CreateTestContactInformationTypeDto());

        var result = await _controller.GetContactInformationType(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var type = okResult!.Value as ContactInformationType;
        Assert.That(type, Is.Not.Null);
        Assert.That(type!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetContactInformationType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetContactInformationType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateContactInformationType Tests

    [Test]
    public async Task CreateContactInformationType_CreatesItem_WithValidData()
    {
        var dto = CreateTestContactInformationTypeDto();

        var result = await _controller.CreateContactInformationType(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as ContactInformationType;

        Assert.That(type!.TypeName, Is.EqualTo(dto.TypeName));

        var saved = await _context.contact_information_type.FirstOrDefaultAsync(i => i.Id == type.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateContactInformationType Tests

    [Test]
    public async Task UpdateContactInformationType_UpdatesItem_WhenExists()
    {
        var created = await CreateContactInformationTypeInDb(CreateTestContactInformationTypeDto());

        var dto = new CreateContactInformationTypeDto
        {
            TypeName = "Updated Type"
        };

        var result = await _controller.UpdateContactInformationType(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.contact_information_type.FindAsync(created.Id);
        Assert.That(updated!.TypeName, Is.EqualTo(dto.TypeName));
    }

    [Test]
    public async Task UpdateContactInformationType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestContactInformationTypeDto();
        var result = await _controller.UpdateContactInformationType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteContactInformationType Tests

    [Test]
    public async Task DeleteContactInformationType_DeletesItem_WhenExists()
    {
        var created = await CreateContactInformationTypeInDb(CreateTestContactInformationTypeDto());

        var result = await _controller.DeleteContactInformationType(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.contact_information_type.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteContactInformationType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteContactInformationType(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateContactInformationTypeDto CreateTestContactInformationTypeDto()
    {
        return new CreateContactInformationTypeDto
        {
            TypeName = "Test Type"
        };
    }

    private async Task<ContactInformationType> CreateContactInformationTypeInDb(CreateContactInformationTypeDto dto)
    {
        var result = await _controller.CreateContactInformationType(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as ContactInformationType;
        return type!;
    }

    #endregion
}