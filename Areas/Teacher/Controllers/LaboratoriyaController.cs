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
	public class LaboratoriyaController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public LaboratoriyaController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var ishlar = await _context.LaboratoriyaIshlari
				.Include(l => l.Fan)
				.Include(l => l.Javoblar)
				.Where(l => l.OqituvchiId == user!.Id)
				.ToListAsync();
			return View(ishlar);
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new LaboratoriyaCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(LaboratoriyaCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			_context.LaboratoriyaIshlari.Add(new LaboratoriyaIshi
			{
				Sarlavha = model.Sarlavha,
				Tavsif = model.Tavsif,
				Talablar = model.Talablar,
				FanId = model.FanId,
				Deadline = model.Deadline,
				OqituvchiId = user!.Id
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Laboratoriya ishi qo'shildi";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Javoblar(int id)
		{
			var ish = await _context.LaboratoriyaIshlari
				.Include(l => l.Javoblar).ThenInclude(j => j.Talaba)
				.FirstOrDefaultAsync(l => l.Id == id);
			return View(ish);
		}

		[HttpPost]
		public async Task<IActionResult> Baholash(int javobId, int ball, string? fikr)
		{
			var j = await _context.LaboratoriyaJavoblari.FindAsync(javobId);
			if (j != null) { j.Ball = ball; j.OqituvchiFikri = fikr; j.Tekshirilgan = true; await _context.SaveChangesAsync(); }
			TempData["Muvaffaqiyat"] = "Baho qo'yildi";
			return RedirectToAction(nameof(Javoblar), new { id = j?.LaboratoriyaIshiId });
		}
	}
}