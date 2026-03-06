using BookShop.Core.Models;

namespace BookShop.Core.Models.Queries
{
    public class PaperQueryModel
    {
        public const int PapersPerPage = 3;

        public string? Size { get; set; }

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPapersCount { get; set; }

        public IEnumerable<PaperViewModel> Papers { get; set; } = new List<PaperViewModel>();
    }
}
