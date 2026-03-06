using BookShop.Core.Models;
using BookShop.Core.Services;
using BookShop.Data;
using BookShop.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace BookShop.Tests
{
    [TestFixture]
    public class BookServiceTests
    {
        private ApplicationDbContext _context;
        private BookService _bookService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _bookService = new BookService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task AddAsync_ShouldAddBook()
        {
            var model = new BookViewModel
            {
                Id = 1,
                Title = "Test Book",
                Description = "This is a test book description that is long enough.",
                AuthorId = "author-id",
                PublishDate = DateTime.Now
            };

            await _bookService.AddAsync(model);

            var book = await _context.Books.FindAsync(1);
            Assert.That(book, Is.Not.Null);
            Assert.That(book.Title, Is.EqualTo("Test Book"));
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnCorrectBook()
        {
            var book = new Book { Id = 1, Title = "Test Book", Description = "Desc", AuthorId = "auth", PublishDate = DateTime.Now };
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            var result = await _bookService.GetByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Title, Is.EqualTo("Test Book"));
        }

        [Test]
        public async Task AllAsync_ShouldReturnFilteredAndPaginatedBooks()
        {
            await _context.Books.AddRangeAsync(new List<Book>
            {
                new Book { Id = 1, Title = "Book 1", Description = "Desc 1", AuthorId = "auth", PublishDate = DateTime.Now },
                new Book { Id = 2, Title = "Book 2", Description = "Desc 2", AuthorId = "auth", PublishDate = DateTime.Now },
                new Book { Id = 3, Title = "Other", Description = "Other Desc", AuthorId = "auth", PublishDate = DateTime.Now }
            });
            await _context.SaveChangesAsync();

            var result = await _bookService.AllAsync(searchTerm: "Book", currentPage: 1, booksPerPage: 1);

            Assert.That(result.TotalBooksCount, Is.EqualTo(2));
            Assert.That(result.Books.Count(), Is.EqualTo(1));
            Assert.That(result.Books.First().Title, Is.EqualTo("Book 1"));
        }
    }
}
