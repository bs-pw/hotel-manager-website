using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class ContactInformationFieldControllerTests
{
    private ContactInformationFieldController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ContactInformationFieldTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new ContactInformationFieldController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.contact_information_field.RemoveRange(_context.contact_information_field);
        _context.SaveChanges();
    }

    #region GetContactInformationFields Tests

    [Test]
    public async Task GetContactInformationFields_Returns0Items()
    {
        var result = await _controller.GetContactInformationFields();
        var fields = result.Value as List<ContactInformationField>;
        Assert.That(fields, Is.Not.Null);
        Assert.That(fields!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetContactInformationFields_Returns1Item()
    {
        await CreateContactInformationFieldInDb(CreateTestContactInformationFieldDto());

        var result = await _controller.GetContactInformationFields();
        var fields = result.Value as List<ContactInformationField>;
        Assert.That(fields, Is.Not.Null);
        Assert.That(fields!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetContactInformationField Tests

    [Test]
    public async Task GetContactInformationField_ReturnsItem_WhenExists()
    {
        var created = await CreateContactInformationFieldInDb(CreateTestContactInformationFieldDto());

        var result = await _controller.GetContactInformationField(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var field = okResult!.Value as ContactInformationField;
        Assert.That(field, Is.Not.Null);
        Assert.That(field!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetContactInformationField_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetContactInformationField(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateContactInformationField Tests

    [Test]
    public async Task CreateContactInformationField_CreatesItem_WithValidData()
    {
        var dto = CreateTestContactInformationFieldDto();

        var result = await _controller.CreateContactInformationField(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var field = createdResult!.Value as ContactInformationField;

        Assert.That(field!.ContactInformationId, Is.EqualTo(dto.ContactInformationId));
        Assert.That(field.ClientId, Is.EqualTo(dto.ClientId));

        var saved = await _context.contact_information_field.FirstOrDefaultAsync(i => i.Id == field.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateContactInformationField Tests

    [Test]
    public async Task UpdateContactInformationField_UpdatesItem_WhenExists()
    {
        var created = await CreateContactInformationFieldInDb(CreateTestContactInformationFieldDto());

        var dto = new CreateContactInformationFieldDto
        {
            ContactInformationId = 2,
            ClientId = 3
        };

        var result = await _controller.UpdateContactInformationField(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.contact_information_field.FindAsync(created.Id);
        Assert.That(updated!.ContactInformationId, Is.EqualTo(dto.ContactInformationId));
        Assert.That(updated.ClientId, Is.EqualTo(dto.ClientId));
    }

    [Test]
    public async Task UpdateContactInformationField_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestContactInformationFieldDto();
        var result = await _controller.UpdateContactInformationField(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteContactInformationField Tests

    [Test]
    public async Task DeleteContactInformationField_DeletesItem_WhenExists()
    {
        var created = await CreateContactInformationFieldInDb(CreateTestContactInformationFieldDto());

        var result = await _controller.DeleteContactInformationField(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.contact_information_field.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteContactInformationField_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteContactInformationField(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateContactInformationFieldDto CreateTestContactInformationFieldDto()
    {
        return new CreateContactInformationFieldDto
        {
            ContactInformationId = 1,
            ClientId = 2
        };
    }

    private async Task<ContactInformationField> CreateContactInformationFieldInDb(CreateContactInformationFieldDto dto)
    {
        var result = await _controller.CreateContactInformationField(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var field = createdResult!.Value as ContactInformationField;
        return field!;
    }

    #endregion
}