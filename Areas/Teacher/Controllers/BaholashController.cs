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
	public class BaholashController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public BaholashController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index(int? fanId)
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			if (!fanId.HasValue) return View(new List<Baho>());

			var baholar = await _context.Baholar.Include(b => b.Talaba).Include(b => b.Fan)
				.Where(b => b.FanId == fanId).ToListAsync();
			ViewBag.FanId = fanId;
			return View(baholar);
		}

		[HttpPost]
		public async Task<IActionResult> QoyishBaho(BahoQoyishVM model)
		{
			_context.Baholar.Add(new Baho
			{
				TalabaId = model.TalabaId,
				FanId = model.FanId,
				Ball = model.Ball,
				Turi = model.Turi,
				Izoh = model.Izoh
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Baho qo'yildi";
			return RedirectToAction(nameof(Index), new { fanId = model.FanId });
		}
	}
}