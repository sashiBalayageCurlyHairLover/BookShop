using BookShop.Core.Models;

namespace BookShop.Core.Models.Queries
{
    public class PenQueryModel
    {
        public const int PensPerPage = 3;

        public string? PenColor { get; set; }

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPensCount { get; set; }

        public IEnumerable<PenViewModel> Pens { get; set; } = new List<PenViewModel>();
    }
}
