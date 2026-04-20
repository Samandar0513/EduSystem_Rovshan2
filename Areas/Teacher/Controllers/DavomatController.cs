using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Teacher.Controllers
{
	[Area("Teacher")]
	[Authorize(Roles = "Teacher")]
	public class DavomatController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public DavomatController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index(int? fanId, DateTime? sana)
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			if (!fanId.HasValue) return View(new DavomatVM());

			var fan = await _context.Fanlar
				.Include(f => f.Guruh).ThenInclude(g => g != null ? g.Talabalar : null)
				.FirstOrDefaultAsync(f => f.Id == fanId);

			var vm = new DavomatVM
			{
				FanId = fanId.Value,
				Sana = sana ?? DateTime.Today,
				Talabalar = fan?.Guruh?.Talabalar.Select(t => new TalabaKeldiMi
				{
					TalabaId = t.Id,
					FullName = t.FullName,
					Keldi = _context.Davomatlar.Any(d => d.TalabaId == t.Id
						&& d.FanId == fanId && d.Sana.Date == (sana ?? DateTime.Today).Date && d.Keldi)
				}).ToList() ?? new()
			};
			return View(vm);
		}

		[HttpPost]
		public async Task<IActionResult> Saqlash(DavomatVM model)
		{
			foreach (var t in model.Talabalar)
			{
				var mavjud = await _context.Davomatlar.FirstOrDefaultAsync(d =>
					d.TalabaId == t.TalabaId && d.FanId == model.FanId && d.Sana.Date == model.Sana.Date);
				if (mavjud != null)
				{
					mavjud.Keldi = t.Keldi;
					mavjud.KechQoldi = t.KechQoldi;
				}
				else
				{
					_context.Davomatlar.Add(new Davomat
					{
						TalabaId = t.TalabaId,
						FanId = model.FanId,
						Sana = model.Sana,
						Keldi = t.Keldi,
						KechQoldi = t.KechQoldi
					});
				}
			}
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Davomat saqlandi";
			return RedirectToAction(nameof(Index), new { fanId = model.FanId });
		}

		public async Task<IActionResult> Statistika(int fanId)
		{
			var fan = await _context.Fanlar.Include(f => f.Guruh)
				.ThenInclude(g => g != null ? g.Talabalar : null)
				.FirstOrDefaultAsync(f => f.Id == fanId);
			var davomatlar = await _context.Davomatlar
				.Include(d => d.Talaba)
				.Where(d => d.FanId == fanId)
				.ToListAsync();
			ViewBag.Fan = fan;
			return View(davomatlar);
		}
	}
}