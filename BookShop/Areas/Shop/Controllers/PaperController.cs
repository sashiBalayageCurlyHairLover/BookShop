using BookShop.Core.Models;
using BookShop.Core.Models.Queries;
using BookShop.Core.Services;
using BookShop.Data;
using BookShop.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static BookShop.Infrastructure.Data.DataConstants;

namespace BookShop.Areas.Shop.Controllers
{
    [Area("Shop")]
	[Authorize]
	public class PaperController : Controller
	{
		private readonly PaperService _service;
		private readonly ApplicationDbContext _context;
		private readonly UserManager<IdentityUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;

		public PaperController(PaperService service, ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
		{
			_service = service;
			_context = context;
			_userManager = userManager;
			_roleManager = roleManager;
		}

		public async Task<IActionResult> All([FromQuery] PaperQueryModel query)
		{
            var result = await _service.AllAsync(
                query.SearchTerm,
                query.CurrentPage,
                PaperQueryModel.PapersPerPage);

            query.TotalPapersCount = result.TotalPapersCount;
            query.Papers = result.Papers;

            return View(query);
		}

		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Add(PaperViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			model.OwnerId = GetUserId();
			await _service.AddAsync(model);

			return RedirectToAction(nameof(All));
		}

		[HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			if (await _context.Papers.FindAsync(id) == null)
			{
				return RedirectToAction(nameof(All));
			}

			var model = await _service.GetByIdAsync(id);

			if (GetUserId() != model.OwnerId)
			{
				if (!User.IsInRole(AdminRole))
				{
					return RedirectToAction(nameof(All));
				}
			}

			TempData[EditPaperId] = id;
			TempData[EditPaperOwnerId] = model.OwnerId;

			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(PaperViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			model.Id = (int)TempData[EditPaperId];
			model.OwnerId = TempData[EditPaperOwnerId].ToString();

			await _service.EditAsync(model);

			return RedirectToAction(nameof(All));
		}

		[HttpGet]
		public async Task<IActionResult> Delete(int id)
		{
			var entity = await _context.Papers.FindAsync(id);
			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			if (GetUserId() != entity.OwnerId)
			{
				if (!User.IsInRole(AdminRole))
				{
					return RedirectToAction(nameof(All));
				}
			}

			TempData[DeletePaperId] = id;

			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Delete()
		{
			int id = (int)TempData[DeletePaperId];

			var entity = await _context.Papers.FindAsync(id);
			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			if (GetUserId() != entity.OwnerId)
			{
				if (!User.IsInRole(AdminRole))
				{
					return RedirectToAction(nameof(All));
				}
			}

			foreach (var paperBuyer in await _context.PaperBuyers.Where(pb => pb.PaperId == id).ToListAsync())
			{
				_context.PaperBuyers.Remove(paperBuyer);
			}

			await _service.DeleteAsync(id);

			return RedirectToAction(nameof(All));
		}

		[HttpGet]
		public async Task<IActionResult> Buy(int id)
		{
			var entity = await _context.Papers.FindAsync(id);

			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			if (entity.OwnerId == GetUserId())
			{
				return RedirectToAction(nameof(All));
			}

			var entityBuyer = await _context.PaperBuyers.FindAsync(GetUserId(), id);

			if (entityBuyer != null)
			{
				return RedirectToAction(nameof(All));
			}

			TempData[BuyPaperId] = id;

			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Buy()
		{
			int id = (int)TempData[BuyPaperId];

			var entity = await _context.Papers.FindAsync(id);

			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			if (entity.OwnerId == GetUserId())
			{
				return RedirectToAction(nameof(All));
			}

			if (await _context.PaperBuyers.FindAsync(GetUserId(), id) != null)
			{
				return RedirectToAction(nameof(All));
			}

			var paperBuyer = new PaperBuyer()
			{
				PaperId = id,
				BuyerId = GetUserId()
			};

			await _context.PaperBuyers.AddAsync(paperBuyer);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(All));
		}

		[HttpGet]
		public async Task<IActionResult> Sell(int id)
		{
			var entity = await _context.Papers.FindAsync(id);

			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			if (await _context.PaperBuyers.FindAsync(GetUserId(), id) == null)
			{
				return RedirectToAction(nameof(All));
			}

			TempData[SellPaperId] = id;

			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Sell()
		{
			int id = (int)TempData[SellPaperId];

			var entity = await _context.Papers.FindAsync(id);

			if (entity == null)
			{
				return RedirectToAction(nameof(All));
			}

			var paperBuyer = await _context.PaperBuyers.FindAsync(GetUserId(), id);

			if (paperBuyer == null)
			{
				return RedirectToAction(nameof(All));
			}

			_context.PaperBuyers.Remove(paperBuyer);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(All));
		}

		public async Task<IActionResult> BoughtPapers()
		{
			var model = await _context.PaperBuyers
				.Where(p => p.BuyerId == GetUserId())
				.ToListAsync();

			return View(model);
		}

		private string GetUserId()
		{
			return User.FindFirst(ClaimTypes.NameIdentifier).Value;
		}
	}
}
