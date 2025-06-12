using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class UserTypeControllerTests
{
    private UserTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "UserTypeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new UserTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.user_type.RemoveRange(_context.user_type);
        _context.SaveChanges();
    }

    #region GetUserTypes Tests

    [Test]
    public async Task GetUserTypes_Returns0Items()
    {
        var result = await _controller.GetUserTypes();
        var types = result.Value as List<UserType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetUserTypes_Returns1Item()
    {
        await CreateUserTypeInDb(CreateTestUserTypeDto());

        var result = await _controller.GetUserTypes();
        var types = result.Value as List<UserType>;
        Assert.That(types, Is.Not.Null);
        Assert.That(types!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetUserType Tests

    [Test]
    public async Task GetUserType_ReturnsItem_WhenExists()
    {
        var created = await CreateUserTypeInDb(CreateTestUserTypeDto());

        var result = await _controller.GetUserType(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var type = okResult!.Value as UserType;
        Assert.That(type, Is.Not.Null);
        Assert.That(type!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetUserType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetUserType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateUserType Tests

    [Test]
    public async Task CreateUserType_CreatesItem_WithValidData()
    {
        var dto = CreateTestUserTypeDto();

        var result = await _controller.CreateUserType(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as UserType;

        Assert.That(type!.Name, Is.EqualTo(dto.Name));

        var saved = await _context.user_type.FirstOrDefaultAsync(i => i.Id == type.Id);
        Assert.That(saved, Is.Not.Null);
    }

    #endregion

    #region UpdateUserType Tests

    [Test]
    public async Task UpdateUserType_UpdatesItem_WhenExists()
    {
        var created = await CreateUserTypeInDb(CreateTestUserTypeDto());

        var dto = new CreateUserTypeDto
        {
            Name = "Updated Name"
        };

        var result = await _controller.UpdateUserType(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.user_type.FindAsync(created.Id);
        Assert.That(updated!.Name, Is.EqualTo(dto.Name));
    }

    [Test]
    public async Task UpdateUserType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestUserTypeDto();
        var result = await _controller.UpdateUserType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteUserType Tests

    [Test]
    public async Task DeleteUserType_DeletesItem_WhenExists()
    {
        var created = await CreateUserTypeInDb(CreateTestUserTypeDto());

        var result = await _controller.DeleteUserTypes(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.user_type.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteUserType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteUserTypes(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateUserTypeDto CreateTestUserTypeDto()
    {
        return new CreateUserTypeDto
        {
            Name = "Test Type"
        };
    }

    private async Task<UserType> CreateUserTypeInDb(CreateUserTypeDto dto)
    {
        var result = await _controller.CreateUserType(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var type = createdResult!.Value as UserType;
        return type!;
    }

    #endregion
}