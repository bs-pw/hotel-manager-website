using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class EmployeeTests
{
    private EmployeeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "EmployeeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new EmployeeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.employee.RemoveRange(_context.employee);
        _context.app_user.RemoveRange(_context.app_user);
        _context.SaveChanges();
    }

    #region GetEmployees Tests

    [Test]
    public async Task GetEmployees_Returns0Employees()
    {
        var result = await _controller.GetEmployees();
        var employees = result.Value as List<Employee>;
        Assert.That(employees, Is.Not.Null);
        Assert.That(employees!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetEmployees_Returns1Employee()
    {
        await CreateEmployeeInDb(CreateTestEmployeeDto());

        var result = await _controller.GetEmployees();
        var employees = result.Value as List<Employee>;
        Assert.That(employees, Is.Not.Null);
        Assert.That(employees!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetEmployee Tests

    [Test]
    public async Task GetEmployee_ReturnsEmployee_WhenExists()
    {
        var created = await CreateEmployeeInDb(CreateTestEmployeeDto());

        var result = await _controller.GetEmployee(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var employee = okResult!.Value as Employee;
        Assert.That(employee, Is.Not.Null);
        Assert.That(employee!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetEmployee_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetEmployee(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateEmployee Tests

    [Test]
    public async Task CreateEmployee_CreatesEmployee_WithValidData()
    {
        var dto = CreateTestEmployeeDto();

        var result = await _controller.CreateEmployee(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var employee = createdResult!.Value as Employee;

        Assert.That(employee!.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(employee.LastName, Is.EqualTo(dto.LastName));

        var savedEmployee = await _context.employee.FirstOrDefaultAsync(e => e.Id == employee.Id);
        Assert.That(savedEmployee, Is.Not.Null);

        var savedUser = await _context.app_user.FirstOrDefaultAsync(u => u.EmployeeId == employee.Id);
        Assert.That(savedUser, Is.Not.Null);
        Assert.That(savedUser!.UsernameMail, Is.EqualTo(dto.UsernameMail));
    }

    #endregion

    #region UpdateEmployee Tests

    [Test]
    public async Task UpdateEmployee_UpdatesEmployee_WhenExists()
    {
        var created = await CreateEmployeeInDb(CreateTestEmployeeDto());

        var dto = new UpdateEmployeeDto
        {
            FirstName = "Updated",
            LastName = "Employee"
        };

        var result = await _controller.UpdateEmployee(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.employee.FindAsync(created.Id);
        Assert.That(updated!.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(updated.LastName, Is.EqualTo(dto.LastName));
    }

    [Test]
    public async Task UpdateEmployee_ReturnsNotFound_WhenNotExists()
    {
        var dto = new UpdateEmployeeDto
        {
            FirstName = "Updated",
            LastName = "Employee"
        };
        var result = await _controller.UpdateEmployee(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteEmployee Tests

    [Test]
    public async Task DeleteEmployee_DeletesEmployee_WhenExists()
    {
        var created = await CreateEmployeeInDb(CreateTestEmployeeDto());

        var result = await _controller.DeleteEmployee(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.employee.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeleteEmployee_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteEmployee(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateEmployeeDto CreateTestEmployeeDto()
    {
        return new CreateEmployeeDto
        {
            UsernameMail = "employee@example.com",
            Password = "testpassword",
            FirstName = "Jan",
            LastName = "Kowalski"
        };
    }

    private async Task<Employee> CreateEmployeeInDb(CreateEmployeeDto dto)
    {
        var result = await _controller.CreateEmployee(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var employee = createdResult!.Value as Employee;
        return employee!;
    }

    #endregion
}