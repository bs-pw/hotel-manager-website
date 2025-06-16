// using NUnit.Framework;
// using backend.Controllers;
// using backend.Models;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// using System;

// [TestFixture]
// public class ReservationControllerTests
// {
//     private ReservationController _controller;
//     private AppDbContext _context;

//     [OneTimeSetUp]
//     public void Setup()
//     {
//         var options = new DbContextOptionsBuilder<AppDbContext>()
//             .UseInMemoryDatabase(databaseName: "ReservationTestDb")
//             .Options;

//         _context = new AppDbContext(options);

//         _context.client_t.Add(new Client { Id = 1, PreferredLanguageId = 1 });
//         _context.SaveChanges();

//         _controller = new ReservationController(_context);
//     }

//     [OneTimeTearDown]
//     public void OneTimeTearDown()
//     {
//         _context.Dispose();
//     }

//     [TearDown]
//     public void TearDown()
//     {
//         _context.reservation.RemoveRange(_context.reservation);
//         _context.SaveChanges();
//     }

//     #region GetReservations Tests

//     [Test]
//     public async Task GetReservations_Returns0Reservations()
//     {
//         var result = await _controller.GetReservations();
//         var reservations = result.Value as List<Reservation>;
//         Assert.That(reservations, Is.Not.Null);
//         Assert.That(reservations!.Count, Is.EqualTo(0));
//     }

//     [Test]
//     public async Task GetReservations_Returns1Reservation()
//     {
//         await CreateReservationInDb(CreateTestReservationDto());

//         var result = await _controller.GetReservations();
//         var reservations = result.Value as List<Reservation>;
//         Assert.That(reservations, Is.Not.Null);
//         Assert.That(reservations!.Count, Is.EqualTo(1));
//     }

//     #endregion

//     #region GetReservation Tests

//     [Test]
//     public async Task GetReservation_ReturnsReservation_WhenExists()
//     {
//         var created = await CreateReservationInDb(CreateTestReservationDto());

//         var result = await _controller.GetReservation(created.Id);
//         Assert.That(result.Result, Is.TypeOf<OkObjectResult>());
//         var okResult = result.Result as OkObjectResult;
//         var reservation = okResult!.Value as Reservation;
//         Assert.That(reservation, Is.Not.Null);
//         Assert.That(reservation!.Id, Is.EqualTo(created.Id));
//     }

//     [Test]
//     public async Task GetReservation_ReturnsNotFound_WhenNotExists()
//     {
//         var result = await _controller.GetReservation(999L);
//         Assert.That(result.Result, Is.TypeOf<NotFoundResult>());
//     }

//     #endregion

//     #region CreateReservation Tests

//     [Test]
//     public async Task CreateReservation_CreatesReservation_WithValidData()
//     {
//         var dto = CreateTestReservationDto();

//         var result = await _controller.CreateReservation(dto);

//         var createdResult = result.Result as CreatedAtActionResult;
//         var reservation = createdResult!.Value as Reservation;

//         Assert.That(reservation!.ClientId, Is.EqualTo(dto.ClientId));
//         Assert.That(reservation.StartDate, Is.EqualTo(dto.StartDate));
//         Assert.That(reservation.EndDate, Is.EqualTo(dto.EndDate));
//         Assert.That(reservation.NumberOfGuests, Is.EqualTo(dto.NumberOfGuests));

//         var saved = await _context.reservation.FirstOrDefaultAsync(i => i.Id == reservation.Id);
//         Assert.That(saved, Is.Not.Null);
//     }

//     #endregion

//     #region UpdateReservation Tests

//     [Test]
//     public async Task UpdateReservation_UpdatesReservation_WhenExists()
//     {
//         var created = await CreateReservationInDb(CreateTestReservationDto());

//         var dto = new CreateReservationDto
//         {
//             ClientId = 1,
//             TotalPrice = 500.00m,
//             StartDate = new DateOnly(2025, 7, 1),
//             EndDate = new DateOnly(2025, 7, 10),
//             NumberOfGuests = 3
//         };

//         var result = await _controller.UpdateReservation(created.Id, dto);

//         Assert.That(result, Is.TypeOf<NoContentResult>());

//         var updated = await _context.reservation.FindAsync(created.Id);
//         Assert.That(updated!.StartDate, Is.EqualTo(dto.StartDate));
//         Assert.That(updated.EndDate, Is.EqualTo(dto.EndDate));
//         Assert.That(updated.NumberOfGuests, Is.EqualTo(dto.NumberOfGuests));
//     }

//     [Test]
//     public async Task UpdateReservation_ReturnsNotFound_WhenNotExists()
//     {
//         var dto = CreateTestReservationDto();
//         var result = await _controller.UpdateReservation(999L, dto);
//         Assert.That(result, Is.TypeOf<NotFoundResult>());
//     }

//     #endregion

//     #region DeleteReservation Tests

//     [Test]
//     public async Task DeleteReservation_DeletesReservation_WhenExists()
//     {
//         var created = await CreateReservationInDb(CreateTestReservationDto());

//         var result = await _controller.DeleteReservation(created.Id);

//         Assert.That(result, Is.TypeOf<NoContentResult>());

//         var deleted = await _context.reservation.FindAsync(created.Id);
//         Assert.That(deleted, Is.Null);
//     }

//     [Test]
//     public async Task DeleteReservation_ReturnsNotFound_WhenNotExists()
//     {
//         var result = await _controller.DeleteReservation(999L);
//         Assert.That(result, Is.TypeOf<NotFoundResult>());
//     }

//     #endregion

//     #region Helper Methods

//     private CreateReservationDto CreateTestReservationDto()
//     {
//         return new CreateReservationDto
//         {
//             ClientId = 1,
//             TotalPrice = 1000.00m,
//             StartDate = new DateOnly(2025, 6, 15),
//             EndDate = new DateOnly(2025, 6, 20),
//             NumberOfGuests = 2,
//             RoomTypeId = 1
//         };
//     }

//     private async Task<Reservation> CreateReservationInDb(CreateReservationDto dto)
//     {
//         var result = await _controller.CreateReservation(dto);
//         var createdResult = result.Result as CreatedAtActionResult;
//         var reservation = createdResult!.Value as Reservation;
//         return reservation!;
//     }

//     #endregion
// }