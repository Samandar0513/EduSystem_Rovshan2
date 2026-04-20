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
	public class ElonlarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public ElonlarController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var elonlar = await _context.Elonlar
				.Include(e => e.Fan)
				.Where(e => e.MualllifId == user!.Id)
				.OrderByDescending(e => e.YaratilganVaqt)
				.ToListAsync();
			return View(elonlar);
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new ElonCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(ElonCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			_context.Elonlar.Add(new Elon
			{
				Sarlavha = model.Sarlavha,
				Mazmun = model.Mazmun,
				FanId = model.FanId,
				MualllifId = user!.Id,
				TelegramgaYuborildi = model.TelegramgaYubor
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "E'lon qo'shildi";
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var e = await _context.Elonlar.FindAsync(id);
			if (e != null) { _context.Elonlar.Remove(e); await _context.SaveChangesAsync(); }
			return RedirectToAction(nameof(Index));
		}
	}
}