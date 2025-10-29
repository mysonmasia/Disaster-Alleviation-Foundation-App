namespace TestProject1
{
    using DisasterAlleviationFoundationApp;
    using DisasterAlleviationFoundationApp.Areas;
    using DisasterAlleviationFoundationApp.Controllers;
    using DisasterAlleviationFoundationApp.Data;
    using DisasterAlleviationFoundationApp.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    [TestClass]
    public class DonationsControllerTests
    {
        private DbContextOptions<DisasterDbContext> _dbOptions;
        private DisasterDbContext _context;

        [TestInitialize]
        public void Setup()
        {
            _dbOptions = new DbContextOptionsBuilder<DisasterDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            _context = new DisasterDbContext(_dbOptions);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [TestMethod]
        public async Task Create_ValidDonation_RedirectsToIndex()
        {
            // Arrange
            var controller = new DonationsController(_context);

            var donation = new Donation
            {
                DonationID = 1,
                UserID = 3,
                ProjectID = 5,
                Amount = 100.00m,
                DonationDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.Create(donation);

            // Assert
            var redirectResult = result as RedirectToActionResult;
            Assert.IsNotNull(redirectResult);
            Assert.AreEqual("Index", redirectResult.ActionName);

            // Also assert donation is in database
            var savedDonation = _context.Donations.FirstOrDefault();
            Assert.IsNotNull(savedDonation);
            Assert.AreEqual(donation.Amount, savedDonation.Amount);
        }

        [TestMethod]
        public async Task Create_InvalidModelState_ReturnsViewWithModel()
        {
            // Arrange
            var controller = new DonationsController(_context);
            controller.ModelState.AddModelError("Amount", "Required");

            var donation = new Donation
            {
                DonationID = 2,
                UserID = 3,
                ProjectID = 7,
                Amount = 0,  // Invalid due to model error
                DonationDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.Create(donation);

            // Assert
            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual(donation, viewResult.Model);
        }
    }
}
