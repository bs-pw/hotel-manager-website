using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class PreferredLanguageControllerTests
{
    private PreferredLanguageController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "PreferredLanguageTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new PreferredLanguageController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.preferred_language.RemoveRange(_context.preferred_language);
        _context.SaveChanges();
    }

    #region GetPreferredLanguages Tests

    [Test]
    public async Task GetPreferredLanguages_Returns0Items()
    {
        var result = await _controller.GetPreferredLanguages();
        var languages = result.Value as List<PreferredLanguage>;
        Assert.That(languages, Is.Not.Null);
        Assert.That(languages!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetPreferredLanguages_Returns1Item()
    {
        await CreatePreferredLanguageInDb(CreateTestPreferredLanguage());

        var result = await _controller.GetPreferredLanguages();
        var languages = result.Value as List<PreferredLanguage>;
        Assert.That(languages, Is.Not.Null);
        Assert.That(languages!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetPreferredLanguage Tests

    [Test]
    public async Task GetPreferredLanguage_ReturnsItem_WhenExists()
    {
        var created = await CreatePreferredLanguageInDb(CreateTestPreferredLanguage());

        var result = await _controller.GetPreferredLanguage(created.LanguageId);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var language = okResult!.Value as PreferredLanguage;
        Assert.That(language, Is.Not.Null);
        Assert.That(language!.LanguageId, Is.EqualTo(created.LanguageId));
    }

    [Test]
    public async Task GetPreferredLanguage_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetPreferredLanguage(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreatePreferredLanguage Tests

    [Test]
    public async Task CreatePreferredLanguage_CreatesItem_WithValidData()
    {
        var dto = CreateTestPreferredLanguage();

        var result = await _controller.CreatePreferredLanguage(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var language = createdResult!.Value as PreferredLanguage;

        Assert.That(language!.LanguageName, Is.EqualTo(dto.LanguageName));

        var saved = await _context.preferred_language.FirstOrDefaultAsync(i => i.LanguageId == language.LanguageId);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdatePreferredLanguage Tests

    [Test]
    public async Task UpdatePreferredLanguage_UpdatesItem_WhenExists()
    {
        var created = await CreatePreferredLanguageInDb(CreateTestPreferredLanguage());

        var dto = new PreferredLanguage
        {
            LanguageId = created.LanguageId,
            LanguageName = "Updated Language"
        };

        var result = await _controller.UpdatePreferredLanguage(created.LanguageId, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.preferred_language.FindAsync(created.LanguageId);
        Assert.That(updated!.LanguageName, Is.EqualTo(dto.LanguageName));
    }

    [Test]
    public async Task UpdatePreferredLanguage_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestPreferredLanguage();
        var result = await _controller.UpdatePreferredLanguage(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeletePreferredLanguage Tests

    [Test]
    public async Task DeletePreferredLanguage_DeletesItem_WhenExists()
    {
        var created = await CreatePreferredLanguageInDb(CreateTestPreferredLanguage());

        var result = await _controller.DeletePreferredLanguage(created.LanguageId);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.preferred_language.FindAsync(created.LanguageId);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeletePreferredLanguage_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeletePreferredLanguage(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private PreferredLanguage CreateTestPreferredLanguage()
    {
        return new PreferredLanguage
        {
            LanguageName = "Test Language"
        };
    }

    private async Task<PreferredLanguage> CreatePreferredLanguageInDb(PreferredLanguage language)
    {
        var result = await _controller.CreatePreferredLanguage(language);
        var createdResult = result.Result as CreatedAtActionResult;
        var created = createdResult!.Value as PreferredLanguage;
        return created!;
    }

    #endregion
}