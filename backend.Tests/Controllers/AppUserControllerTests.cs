using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class AppUserControllerTests
{
    private AppUserController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "AppUserTestDb")
            .Options;

        _context = new AppDbContext(options);

        // Dodaj wymagane zależności do UserType, Employee, Client
        _context.user_type.Add(new UserType { Id = 1, Name = "admin" });
        _context.user_type.Add(new UserType { Id = 2, Name = "employee" });
        _context.user_type.Add(new UserType { Id = 3, Name = "client" });

        _context.employee.Add(new Employee { Id = 1, FirstName = "Jan", LastName = "Kowalski" });
        _context.client_t.Add(new Client { Id = 1, PreferredLanguageId = 1 });

        _context.SaveChanges();

        _controller = new AppUserController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.app_user.RemoveRange(_context.app_user);
        _context.SaveChanges();
    }

    #region GetAppUsers Tests

    [Test]
    public async Task GetAppUsers_Returns0Users()
    {
        var result = await _controller.GetAppUsers();
        var okResult = result.Result as OkObjectResult;
        var users = okResult?.Value as IEnumerable<NoPasswordAppUserDto>;
        Assert.That(users, Is.Empty);
    }

    [Test]
    public async Task GetAppUsers_Returns1User()
    {
        _context.app_user.Add(CreateTestAppUser(1));
        _context.SaveChanges();

        var result = await _controller.GetAppUsers();
        var okResult = result.Result as OkObjectResult;
        var users = okResult?.Value as IEnumerable<NoPasswordAppUserDto>;
        Assert.That(users, Is.Not.Empty);
        Assert.That(users, Has.Exactly(1).Items);
    }

    #endregion

    #region GetAppUser Tests

    [Test]
    public async Task GetAppUser_ReturnsUser_WhenExists()
    {
        var user = CreateTestAppUser(1);
        _context.app_user.Add(user);
        _context.SaveChanges();

        var result = await _controller.GetAppUser(1);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var returnedUser = okResult!.Value as NoPasswordAppUserDto;
        Assert.That(returnedUser!.Id, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAppUser_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetAppUser(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateAppUser Tests

    [Test]
    public async Task CreateAppUser_CreatesUser_WithValidData()
    {
        var dto = CreateTestCreateAppUserDto();

        var result = await _controller.CreateAppUser(dto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        var user = createdResult!.Value as AppUser;

        Assert.That(user!.UsernameMail, Is.EqualTo(dto.UsernameMail));

        var savedUser = await _context.app_user.FirstOrDefaultAsync(u => u.UsernameMail == dto.UsernameMail);
        Assert.That(savedUser, Is.Not.Null);
    }

    #endregion

    #region UpdateAppUser Tests

    [Test]
    public async Task UpdateAppUser_UpdatesUser_WhenExists()
    {
        var user = CreateTestAppUser(1);
        _context.app_user.Add(user);
        _context.SaveChanges();

        var dto = new UpdateAppUserDto
        {
            UsernameMail = "updated@example.com",
            Password = "updatedpassword",
            UserTypeId = 2
        };

        var result = await _controller.UpdateAppUser(1, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updatedUser = await _context.app_user.FindAsync(1L);
        Assert.That(updatedUser!.UsernameMail, Is.EqualTo(dto.UsernameMail));
        Assert.That(updatedUser.UserTypeId, Is.EqualTo(dto.UserTypeId));
        Assert.That(BCrypt.Net.BCrypt.Verify("updatedpassword", updatedUser.PasswordHash), Is.True);
    }

    [Test]
    public async Task UpdateAppUser_ReturnsNotFound_WhenNotExists()
    {
        var dto = new UpdateAppUserDto
        {
            UsernameMail = "notfound@example.com",
            Password = "password",
            UserTypeId = 1
        };
        var result = await _controller.UpdateAppUser(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteAppUser Tests

    [Test]
    public async Task DeleteAppUser_DeletesUser_WhenExists()
    {
        var user = CreateTestAppUser(1);
        _context.app_user.Add(user);
        _context.SaveChanges();

        var result = await _controller.DeleteAppUser(1);

        Assert.That(result, Is.TypeOf<NoContentResult>());
        var deletedUser = await _context.app_user.FindAsync(1L);
        Assert.That(deletedUser, Is.Null);
    }

    [Test]
    public async Task DeleteAppUser_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteAppUser(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private AppUser CreateTestAppUser(int id)
    {
        return new AppUser
        {
            Id = id,
            UsernameMail = $"user{id}@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("testpassword"),
            UserTypeId = 1
        };
    }

    private CreateAppUserDto CreateTestCreateAppUserDto()
    {
        return new CreateAppUserDto
        {
            UsernameMail = "user@example.com",
            Password = "testpassword",
            UserTypeId = 1
        };
    }

    #endregion
}