using BookShop.Core.Models;
using BookShop.Core.Services;
using BookShop.Data;
using BookShop.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BookShop.Tests
{
    [TestFixture]
    public class PaperServiceTests
    {
        private ApplicationDbContext _context;
        private PaperService _paperService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _paperService = new PaperService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldAddPaper()
        {
            var model = new PaperViewModel
            {
                Id = 1,
                Color = "White",
                Size = "A4",
                Manufacturer = "Test Paper Manufacturer",
                OwnerId = "owner-id"
            };

            await _paperService.AddAsync(model);

            var paper = await _context.Papers.FindAsync(1);
            Assert.That(paper, Is.Not.Null);
            Assert.That(paper.Color, Is.EqualTo("White"));
        }

        [Test]
        public async Task AllAsync_ShouldReturnFilteredAndPaginatedPapers()
        {
            await _context.Papers.AddRangeAsync(new List<Paper>
            {
                new Paper { Id = 1, Color = "White", Size = "A4", Manufacturer = "Man 1", OwnerId = "owner" },
                new Paper { Id = 2, Color = "Cream", Size = "A5", Manufacturer = "Man 1", OwnerId = "owner" },
                new Paper { Id = 3, Color = "Yellow", Size = "A3", Manufacturer = "Other", OwnerId = "owner" }
            });
            await _context.SaveChangesAsync();

            var result = await _paperService.AllAsync(searchTerm: "Man 1", currentPage: 1, papersPerPage: 1);

            Assert.That(result.TotalPapersCount, Is.EqualTo(2));
            Assert.That(result.Papers.Count(), Is.EqualTo(1));
        }
    }
}
