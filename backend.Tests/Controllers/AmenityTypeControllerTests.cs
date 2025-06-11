using NUnit.Framework;
using backend.Controllers;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

[TestFixture]
public class AmenityTypeControllerTests
{
    private AmenityTypeController _controller;
    private AppDbContext _context;

    [OneTimeSetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "AmenityTypeTestDb")
            .Options;

        _context = new AppDbContext(options);
        _controller = new AmenityTypeController(_context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _context.Dispose();
    }

    [TearDown]
    public void TearDown()
    {
        _context.amenity_type.RemoveRange(_context.amenity_type);
        _context.SaveChanges();
    }

    #region GetAmenityTypes Tests

    [Test]
    public async Task GetAmenityTypes_Returns0Amenities()
    {
        var result = await _controller.GetAmenityTypes();
        var amenities = result.Value as List<AmenityType>;
        Assert.That(amenities, Is.Not.Null);
        Assert.That(amenities!.Count, Is.EqualTo(0));
    }

    [Test]
    public async Task GetAmenityTypes_Returns1Amenity()
    {
        _context.amenity_type.AddRange(CreateTestAmenityType(1));
        _context.SaveChanges();

        var result = await _controller.GetAmenityTypes();
        var amenities = result.Value as List<AmenityType>;
        Assert.That(amenities, Is.Not.Null);
        Assert.That(amenities, Has.Count.EqualTo(1));
    }

    #endregion

    #region GetAmenityType Tests

    [Test]
    public async Task GetAmenityType_ReturnsAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityType(1);
        _context.amenity_type.Add(amenity);
        _context.SaveChanges();

        var result = await _controller.GetAmenityType(1);
        Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
        var okResult = result.Result as OkObjectResult;
        var returnedAmenity = okResult!.Value as AmenityType;
        Assert.That(returnedAmenity!.Id, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAmenityType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.GetAmenityType(999);
        Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region CreateAmenityType Tests

    [Test]
    public async Task CreateAmenityType_CreatesAmenity_WithValidData()
    {
        var dto = CreateTestAmenityTypeDto();

        var result = await _controller.CreateAmenityType(dto);

        Assert.That(result.Result, Is.TypeOf<CreatedAtActionResult>());
        var createdResult = result.Result as CreatedAtActionResult;
        var amenity = createdResult!.Value as AmenityType;

        Assert.That(amenity!.Name, Is.EqualTo(dto.Name));
        Assert.That(amenity.Description, Is.EqualTo(dto.Description));

        var savedAmenity = await _context.amenity_type.FirstOrDefaultAsync(a => a.Name == dto.Name);
        Assert.That(savedAmenity, Is.Not.Null);
    }

    #endregion

    #region UpdateAmenityType Tests

    [Test]
    public async Task UpdateAmenityType_UpdatesAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityType(1);
        _context.amenity_type.Add(amenity);
        _context.SaveChanges();

        var dto = new CreateAmenityTypeDto
        {
            Name = "Updated Amenity",
            Description = "Updated Description"
        };

        var result = await _controller.UpdateAmenityType(1, dto);

        Assert.That(result, Is.TypeOf<NoContentResult>());

        var updatedAmenity = await _context.amenity_type.FindAsync(1);
        Assert.That(updatedAmenity!.Name, Is.EqualTo(dto.Name));
        Assert.That(updatedAmenity.Description, Is.EqualTo(dto.Description));
    }

    [Test]
    public async Task UpdateAmenityType_ReturnsNotFound_WhenNotExists()
    {
        var dto = CreateTestAmenityTypeDto();
        var result = await _controller.UpdateAmenityType(999, dto);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region DeleteAmenityType Tests

    [Test]
    public async Task DeleteAmenityType_DeletesAmenity_WhenExists()
    {
        var amenity = CreateTestAmenityType(1);
        _context.amenity_type.Add(amenity);
        _context.SaveChanges();

        var result = await _controller.DeleteAmenityType(1);

        Assert.That(result, Is.TypeOf<NoContentResult>());
        var deletedAmenity = await _context.amenity_type.FindAsync(1);
        Assert.That(deletedAmenity, Is.Null);
    }

    [Test]
    public async Task DeleteAmenityType_ReturnsNotFound_WhenNotExists()
    {
        var result = await _controller.DeleteAmenityType(999);
        Assert.That(result, Is.TypeOf<NotFoundResult>());
    }

    #endregion

    #region Helper Methods

    private AmenityType CreateTestAmenityType(int id)
    {
        return new AmenityType
        {
            Id = id,
            Name = "Test Amenity",
            Description = "Test Description"
        };
    }

    private CreateAmenityTypeDto CreateTestAmenityTypeDto()
    {
        return new CreateAmenityTypeDto
        {
            Name = "Test Amenity",
            Description = "Test Description"
        };
    }

    #endregion
}