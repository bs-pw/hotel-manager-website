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
public class ClientControllerTests
{
    private ClientController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "ClientTestDb")
            .Options;

        _context = new AppDbContext(options);

        _controller = new ClientController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.client_t.RemoveRange(_context.client_t);
        _context.app_user.RemoveRange(_context.app_user);
        _context.SaveChanges();
    }

    #region GetClients Tests

    [Test]
    public async Task GetClients_Returns0Clients()
    {
        var result = await _controller.GetClients();
        var clients = (result.Value as List<Client>)!;
        Assert.That(clients.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetClients_Returns1Client()
    {
        await CreateClientInDb(CreateTestClientDto());

        var result = await _controller.GetClients();
        var clients = (result.Value as List<Client>)!;
        Assert.That(clients.Count, Is.EqualTo(1));
    }

    #endregion

    #region GetClient Tests

    [Test]
    public async Task GetClient_ReturnsClient_WhenExists()
    {
        var createdClient = await CreateClientInDb(CreateTestClientDto());

        var result = await _controller.GetClient(createdClient.Id);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var client = okResult!.Value as Client;
        Assert.That(client, Is.Not.Null);
        Assert.That(client!.Id, Is.EqualTo(createdClient.Id));
    }

    [Test]
    public async Task GetClient_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetClient(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateClient Tests

    [Test]
    public async Task CreateClient_CreatesClient_WithValidData()
    {
        var dto = CreateTestClientDto();

        var result = await _controller.CreateClient(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        var client = createdResult!.Value as Client;

        Assert.That(client!.PreferredLanguage, Is.EqualTo(dto.PreferredLanguage));

        var savedClient = await _context.client_t.FirstOrDefaultAsync(c => c.Id == client.Id);
        Assert.That(savedClient, Is.Not.Null);

        var savedUser = await _context.app_user.FirstOrDefaultAsync(u => u.ClientId == client.Id);
        Assert.That(savedUser, Is.Not.Null);
        Assert.That(savedUser!.UsernameMail, Is.EqualTo(dto.UsernameMail));
    }

    #endregion

    #region UpdateClient Tests

    [Test]
    public async Task UpdateClient_UpdatesClient_WhenExists()
    {
        var createdClient = await CreateClientInDb(CreateTestClientDto());

        var dto = new UpdateClientDto
        {
            PreferredLanguage = 2
        };

        var result = await _controller.UpdateClient(createdClient.Id, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updatedClient = await _context.client_t.FindAsync(createdClient.Id);
        Assert.That(updatedClient!.PreferredLanguage, Is.EqualTo(dto.PreferredLanguage));
    }

    [Test]
    public async Task UpdateClient_ReturnsNotFound_WhenNotExists()
    {
        var dto = new UpdateClientDto { PreferredLanguage = 2 };
        var result = await _controller.UpdateClient(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteClient Tests

    [Test]
    public async Task DeleteClient_DeletesClient_WhenExists()
    {
        var createdClient = await CreateClientInDb(CreateTestClientDto());

        var result = await _controller.DeleteClient(createdClient.Id);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var deletedClient = await _context.client_t.FindAsync(createdClient.Id);
        Assert.That(deletedClient, Is.Null);
    }

    [Test]
    public async Task DeleteClient_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteClient(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private CreateClientDto CreateTestClientDto()
    {
        return new CreateClientDto
        {
            UsernameMail = "client@example.com",
            Password = "testpassword",
            PreferredLanguage = 1
        };
    }

    private async Task<Client> CreateClientInDb(CreateClientDto dto)
    {
        var result = await _controller.CreateClient(dto);
        var createdResult = result.Result as CreatedAtActionResult;
        var client = createdResult!.Value as Client;
        return client!;
    }

    #endregion
}