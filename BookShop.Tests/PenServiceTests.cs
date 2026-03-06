using BookShop.Core.Models;
using BookShop.Core.Services;
using BookShop.Data;
using BookShop.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BookShop.Tests
{
    [TestFixture]
    public class PenServiceTests
    {
        private ApplicationDbContext _context;
        private PenService _penService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _penService = new PenService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldAddPen()
        {
            var model = new PenViewModel
            {
                Id = 1,
                PenColor = "Blue",
                Manufacturer = "Test Manufacturer",
                InkCapacity = 50.0,
                OwnerId = "owner-id"
            };

            await _penService.AddAsync(model);

            var pen = await _context.Pens.FindAsync(1);
            Assert.That(pen, Is.Not.Null);
            Assert.That(pen.PenColor, Is.EqualTo("Blue"));
        }

        [Test]
        public async Task AllAsync_ShouldReturnFilteredAndPaginatedPens()
        {
            await _context.Pens.AddRangeAsync(new List<Pen>
            {
                new Pen { Id = 1, PenColor = "Blue", Manufacturer = "Man 1", InkCapacity = 50, OwnerId = "owner" },
                new Pen { Id = 2, PenColor = "Black", Manufacturer = "Man 2", InkCapacity = 40, OwnerId = "owner" },
                new Pen { Id = 3, PenColor = "Red", Manufacturer = "Other", InkCapacity = 30, OwnerId = "owner" }
            });
            await _context.SaveChangesAsync();

            var result = await _penService.AllAsync(searchTerm: "Man", currentPage: 1, pensPerPage: 1);

            Assert.That(result.TotalPensCount, Is.EqualTo(2));
            Assert.That(result.Pens.Count(), Is.EqualTo(1));
        }
    }
}
