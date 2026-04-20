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
	public class TestlarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public TestlarController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var testlar = await _context.Testlar
				.Include(t => t.Fan)
				.Include(t => t.Savollar)
				.Include(t => t.Natijalar)
				.Where(t => t.Fan.OqituvchiId == user!.Id)
				.ToListAsync();
			return View(testlar);
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new TestCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(TestCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			_context.Testlar.Add(new Test
			{
				Nomi = model.Nomi,
				FanId = model.FanId,
				VaqtDaqiqa = model.VaqtDaqiqa,
				UrinishlarSoni = model.UrinishlarSoni,
				BoshlanishVaqti = model.BoshlanishVaqti,
				TugashVaqti = model.TugashVaqti,
				FaceIdKerak = model.FaceIdKerak
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Test yaratildi";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Savollar(int id)
		{
			var test = await _context.Testlar
				.Include(t => t.Savollar).ThenInclude(s => s.Javoblar)
				.Include(t => t.Fan)
				.FirstOrDefaultAsync(t => t.Id == id);
			return View(test);
		}

		[HttpPost]
		public async Task<IActionResult> SavolQosh(SavolCreateVM model)
		{
			var savol = new TestSavol { Savol = model.Savol, TestId = model.TestId, Ball = model.Ball };
			_context.TestSavollar.Add(savol);
			await _context.SaveChangesAsync();
			foreach (var j in model.Javoblar.Where(j => !string.IsNullOrEmpty(j.Matn)))
			{
				_context.TestJavoblar.Add(new TestJavob
				{ Javob = j.Matn, TogriBi = j.TogriBi, SavolId = savol.Id });
			}
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Savol qo'shildi";
			return RedirectToAction(nameof(Savollar), new { id = model.TestId });
		}

		public async Task<IActionResult> Natijalar(int id)
		{
			var natijalar = await _context.TestNatijalari
				.Include(n => n.Talaba).Include(n => n.Test)
				.Where(n => n.TestId == id)
				.OrderByDescending(n => n.TugaganVaqt)
				.ToListAsync();
			ViewBag.TestNomi = (await _context.Testlar.FindAsync(id))?.Nomi;
			return View(natijalar);
		}
	}
}