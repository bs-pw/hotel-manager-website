using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

[TestFixture]
public class PersonControllerTests
{
    private PersonController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "PersonTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new PersonController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.person_t.RemoveRange(_context.person_t);
        _context.client_t.RemoveRange(_context.client_t);
        _context.app_user.RemoveRange(_context.app_user);
        _context.SaveChanges();
    }

    #region GetPersons Tests

    [Test]
    public async Task GetPersons_Returns0Persons()
    {
        var result = await _controller.GetPersons();
        var persons = result.Value as List<Person>;
        Assert.That(persons, Is.Not.Null);
        Assert.That(persons!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetPersons_Returns1Person()
    {
        await CreatePersonInDb(CreateTestPersonDto());

        var result = await _controller.GetPersons();
        var persons = result.Value as List<Person>;
        Assert.That(persons, Is.Not.Null);
        Assert.That(persons!.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetPerson Tests

    [Test]
    public async Task GetPerson_ReturnsPerson_WhenExists()
    {
        var created = await CreatePersonInDb(CreateTestPersonDto());

        var result = await _controller.GetPerson(created.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var person = okResult!.Value as Person;
        Assert.That(person, Is.Not.Null);
        Assert.That(person!.Id, Is.EqualTo(created.Id));
    }

    [Test]
    public async Task GetPerson_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetPerson(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreatePerson Tests

    [Test]
    public async Task CreatePerson_CreatesPerson_WithValidData()
    {
        var dto = CreateTestPersonDto();

        var result = await _controller.CreatePerson(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var person = createdResult!.Value as Person;

        Assert.That(person!.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(person.LastName, Is.EqualTo(dto.LastName));
        Assert.That(person.DateOfBirth, Is.EqualTo(dto.DateOfBirth));
        Assert.That(person.Gender, Is.EqualTo(dto.Gender));

        var saved = await _context.person_t.FirstOrDefaultAsync(i => i.Id == person.Id);
        Assert.That(saved, Is.Not.Null);

        var savedClient = await _context.client_t.FirstOrDefaultAsync(c => c.Id == person.Id);
        Assert.That(savedClient, Is.Not.Null);

        var savedUser = await _context.app_user.FirstOrDefaultAsync(u => u.ClientId == person.Id);
        Assert.That(savedUser, Is.Not.Null);
        Assert.That(savedUser!.UsernameMail, Is.EqualTo(dto.UsernameMail));
    }

    #endregion

    #region UpdatePerson Tests

    [Test]
    public async Task UpdatePerson_UpdatesPerson_WhenExists()
    {
        var created = await CreatePersonInDb(CreateTestPersonDto());

        var dto = new UpdatePersonDto
        {
            FirstName = "Updated",
            LastName = "Person",
            DateOfBirth = new DateOnly(2000, 1, 1),
            Gender = "F"
        };

        var result = await _controller.UpdatePerson(created.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updated = await _context.person_t.FindAsync(created.Id);
        Assert.That(updated!.FirstName, Is.EqualTo(dto.FirstName));
        Assert.That(updated.LastName, Is.EqualTo(dto.LastName));
        Assert.That(updated.DateOfBirth, Is.EqualTo(dto.DateOfBirth));
        Assert.That(updated.Gender, Is.EqualTo(dto.Gender));
    }

    [Test]
    public async Task UpdatePerson_ReturnsNotFound_WhenNotExists()
    {
        var dto = new UpdatePersonDto
        {
            FirstName = "Updated",
            LastName = "Person",
            DateOfBirth = new DateOnly(2000, 1, 1),
            Gender = "F"
        };
        var result = await _controller.UpdatePerson(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeletePerson Tests

    [Test]
    public async Task DeletePerson_DeletesPerson_WhenExists()
    {
        var created = await CreatePersonInDb(CreateTestPersonDto());

        var result = await _controller.DeletePerson(created.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deleted = await _context.person_t.FindAsync(created.Id);
        Assert.That(deleted, Is.Null);
    }

    [Test]
    public async Task DeletePerson_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeletePerson(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreatePersonDto CreateTestPersonDto()
    {
        return new CreatePersonDto
        {
            UsernameMail = "person@example.com",
            Password = "testpassword",
            PreferredLanguage = 1,
            FirstName = "Jan",
            LastName = "Kowalski",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Gender = "M"
        };
    }

    private async Task<Person> CreatePersonInDb(CreatePersonDto dto)
    {
        var result = await _controller.CreatePerson(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var person = createdResult!.Value as Person;
        return person!;
    }

    #endregion
}