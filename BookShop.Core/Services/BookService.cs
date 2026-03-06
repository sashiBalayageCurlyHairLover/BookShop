using BookShop.Core.Contracts;
using BookShop.Core.Models;
using BookShop.Core.Models.Queries;
using BookShop.Data;
using BookShop.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShop.Core.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BookViewModel model)
        {
            var entity = new Book()
            {
                AuthorId = model.AuthorId,
                Description = model.Description,
                Id = model.Id,
                PublishDate = model.PublishDate,
                Title = model.Title
            };

            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Books.FindAsync(id);
            if (entity != null)
            {
                _context.Books.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task EditAsync(BookViewModel model)
        {
            var entity = new Book()
            {
                AuthorId = model.AuthorId,
                Description = model.Description,
                Id = model.Id,
                PublishDate = model.PublishDate,
                Title = model.Title
            };

            _context.Books.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<BookViewModel?> GetByIdAsync(int id)
        {
            return await _context.Books.Where(b => b.Id == id).Select(b => new BookViewModel()
            {
                AuthorId = b.AuthorId,
                Description = b.Description,
                Id = b.Id,
                PublishDate = b.PublishDate,
                Title = b.Title
            }).FirstOrDefaultAsync();
        }

        public async Task<BookQueryModel> AllAsync(
            string? searchTerm = null,
            int currentPage = 1,
            int booksPerPage = 1)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = books.Where(b => b.Title.Contains(searchTerm) ||
                    b.Description.Contains(searchTerm));
            }

            var totalBooks = await books.CountAsync();

            var booksResult = await books
                .Skip((currentPage - 1) * booksPerPage)
                .Take(booksPerPage)
                .Select(b => new BookViewModel()
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    PublishDate = b.PublishDate,
                    AuthorId = b.AuthorId
                }).ToListAsync();

            return new BookQueryModel
            {
                Books = booksResult,
                TotalBooksCount = totalBooks,
                CurrentPage = currentPage,
                SearchTerm = searchTerm
            };
        }
    }
}
