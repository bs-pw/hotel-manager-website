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
public class ContactInformationControllerTests
{
    private ContactInformationController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ContactInformationTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new ContactInformationController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.contact_information.RemoveRange(_context.contact_information);
        _context.SaveChanges();
    }

    #region GetContactInformations Tests

    [Test]
    public async Task GetContactInformations_Returns0Items()
    {
        var result = await _controller.GetContactInformations();
        var infos = (result.Value as List<ContactInformation>)!;
        Assert.That(infos.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetContactInformations_Returns1Item()
    {
        await CreateContactInformationInDb(CreateTestContactInformationDto());

        var result = await _controller.GetContactInformations();
        var infos = (result.Value as List<ContactInformation>)!;
        Assert.That(infos.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetContactInformation Tests

    [Test]
    public async Task GetContactInformation_ReturnsItem_WhenExists()
    {
        var created = await CreateContactInformationInDb(CreateTestContactInformationDto());

        var result = await _controller.GetContactInformation(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var info = okResult!.Value as ContactInformation;
        Assert.That(info, Is.Not.Null);
        Assert.That(info!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetContactInformation_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetContactInformation(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateContactInformation Tests

    [Test]
    public async Task CreateContactInformation_CreatesItem_WithValidData()
    {
        var dto = CreateTestContactInformationDto();

        var result = await _controller.CreateContactInformation(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var info = createdResult!.Value as ContactInformation;

        Assert.That(info!.ContactInformationTypeId, Is.EqualTo(dto.ContactInformationTypeId));
        Assert.That(info.Info, Is.EqualTo(dto.Info));
        Assert.That(info.Date, Is.EqualTo(dto.Date));

        var saved = await _context.contact_information.FirstOrDefaultAsync(i => i.Id == info.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateContactInformation Tests

    [Test]
    public async Task UpdateContactInformation_UpdatesItem_WhenExists()
    {
        var created = await CreateContactInformationInDb(CreateTestContactInformationDto());

        var dto = new CreateContactInformationDto
        {
            ContactInformationTypeId = 2,
            Info = "Updated info",
            Date = new DateOnly(2025, 6, 12)
        };

        var result = await _controller.UpdateContactInformation(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.contact_information.FindAsync(created.Id);
        Assert.That(updated!.ContactInformationTypeId, Is.EqualTo(dto.ContactInformationTypeId));
        Assert.That(updated.Info, Is.EqualTo(dto.Info));
        Assert.That(updated.Date, Is.EqualTo(dto.Date));
    }

    [Test]
    public async Task UpdateContactInformation_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestContactInformationDto();
        var result = await _controller.UpdateContactInformation(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteContactInformation Tests

    [Test]
    public async Task DeleteContactInformation_DeletesItem_WhenExists()
    {
        var created = await CreateContactInformationInDb(CreateTestContactInformationDto());

        var result = await _controller.DeleteContactInformation(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.contact_information.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteContactInformation_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteContactInformation(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateContactInformationDto CreateTestContactInformationDto()
    {
        return new CreateContactInformationDto
        {
            ContactInformationTypeId = 1,
            Info = "Test info",
            Date = new DateOnly(2025, 6, 11)
        };
    }

    private async Task<ContactInformation> CreateContactInformationInDb(CreateContactInformationDto dto)
    {
        var result = await _controller.CreateContactInformation(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var info = createdResult!.Value as ContactInformation;
        return info!;
    }

    #endregion
}