using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class CompanyControllerTests
{
    private CompanyController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "CompanyTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new CompanyController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.company_t.RemoveRange(_context.company_t);
        _context.client_t.RemoveRange(_context.client_t);
        _context.app_user.RemoveRange(_context.app_user);
        _context.SaveChanges();
    }

    #region GetCompanies Tests

    [Test]
    public async Task GetCompanies_Returns0Companies()
    {
        var result = await _controller.GetCompanies();
        var companies = (result.Value as List<Company>)!;
        Assert.That(companies.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetCompanies_Returns1Company()
    {
        await CreateCompanyInDb(CreateTestCompanyDto());

        var result = await _controller.GetCompanies();
        var companies = (result.Value as List<Company>)!;
        Assert.That(companies.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetCompany Tests

    [Test]
    public async Task GetCompany_ReturnsCompany_WhenExists()
    {
        var createdCompany = await CreateCompanyInDb(CreateTestCompanyDto());

        var result = await _controller.GetCompany(createdCompany.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var company = okResult!.Value as Company;
        Assert.That(company, Is.Not.Null);
        Assert.That(company!.Id, Is.EqualTo(createdCompany.Id));
    }

    [Test]
    public async Task GetCompany_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetCompany(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateCompany Tests

    [Test]
    public async Task CreateCompany_CreatesCompany_WithValidData()
    {
        var dto = CreateTestCompanyDto();

        var result = await _controller.CreateCompany(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var company = createdResult!.Value as Company;

        Assert.That(company!.CompanyName, Is.EqualTo(dto.CompanyName));
        Assert.That(company.TaxId, Is.EqualTo(dto.TaxId));

        var savedCompany = await _context.company_t.FirstOrDefaultAsync(c => c.Id == company.Id);
        Assert.That(savedCompany, Is.Not.Null);

        var savedClient = await _context.client_t.FirstOrDefaultAsync(c => c.Id == company.Id);
        Assert.That(savedClient, Is.Not.Null);

        var savedUser = await _context.app_user.FirstOrDefaultAsync(u => u.ClientId == company.Id);
        Assert.That(savedUser, Is.Not.Null);
        Assert.That(savedUser!.UsernameMail, Is.EqualTo(dto.UsernameMail));
    }

    #endregion

    #region UpdateCompany Tests

    [Test]
    public async Task UpdateCompany_UpdatesCompany_WhenExists()
    {
        var createdCompany = await CreateCompanyInDb(CreateTestCompanyDto());

        var dto = new UpdateCompanyDto
        {
            CompanyName = "Updated Company",
            TaxId = "UpdatedTaxId"
        };

        var result = await _controller.UpdateCompany(createdCompany.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updatedCompany = await _context.company_t.FindAsync(createdCompany.Id);
        Assert.That(updatedCompany!.CompanyName, Is.EqualTo(dto.CompanyName));
        Assert.That(updatedCompany.TaxId, Is.EqualTo(dto.TaxId));
    }

    [Test]
    public async Task UpdateCompany_ReturnsNotFound_WhenNotExists()
    {
        var dto = new UpdateCompanyDto
        {
            CompanyName = "Updated Company",
            TaxId = "UpdatedTaxId"
        };
        var result = await _controller.UpdateCompany(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteCompany Tests

    [Test]
    public async Task DeleteCompany_DeletesCompany_WhenExists()
    {
        var createdCompany = await CreateCompanyInDb(CreateTestCompanyDto());

        var result = await _controller.DeleteCompany(createdCompany.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deletedCompany = await _context.company_t.FindAsync(createdCompany.Id);
        Assert.That(deletedCompany, Is.Null);
    }

    [Test]
    public async Task DeleteCompany_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteCompany(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateCompanyDto CreateTestCompanyDto()
    {
        return new CreateCompanyDto
        {
            UsernameMail = "company@example.com",
            Password = "testpassword",
            PreferredLanguage = 1,
            CompanyName = "Test Company",
            TaxId = "1234567890"
        };
    }

    private async Task<Company> CreateCompanyInDb(CreateCompanyDto dto)
    {
        var result = await _controller.CreateCompany(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var company = createdResult!.Value as Company;
        return company!;
    }

    #endregion
}