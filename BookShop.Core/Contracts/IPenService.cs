using BookShop.Core.Models;
using BookShop.Core.Models.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShop.Core.Contracts
{
    public interface IPenService
    {
        Task AddAsync(PenViewModel model);

        Task DeleteAsync(int id);

        Task EditAsync(PenViewModel model);

        Task<PenViewModel?> GetByIdAsync(int id);

        Task<PenQueryModel> AllAsync(
            string? searchTerm = null,
            int currentPage = 1,
            int pensPerPage = 1);
    }
}
