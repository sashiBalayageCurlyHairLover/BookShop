using BookShop.Core.Models;

namespace BookShop.Core.Models.Queries
{
    public class BookQueryModel
    {
        public const int BooksPerPage = 3;

        public string? Title { get; set; }

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalBooksCount { get; set; }

        public IEnumerable<BookViewModel> Books { get; set; } = new List<BookViewModel>();
    }
}
