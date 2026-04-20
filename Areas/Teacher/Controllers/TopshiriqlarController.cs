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
	public class TopshiriqlarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IWebHostEnvironment _env;

		public TopshiriqlarController(AppDbContext context, UserManager<ApplicationUser> um, IWebHostEnvironment env)
		{
			_context = context;
			_userManager = um;
			_env = env;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var topshiriqlar = await _context.Topshiriqlar
				.Include(t => t.Fan).Include(t => t.Javoblar)
				.Where(t => t.OqituvchiId == user!.Id)
				.OrderByDescending(t => t.YaratilganVaqt)
				.ToListAsync();
			return View(topshiriqlar);
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new TopshiriqCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(TopshiriqCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			_context.Topshiriqlar.Add(new Topshiriq
			{
				Sarlavha = model.Sarlavha,
				Tavsif = model.Tavsif,
				Deadline = model.Deadline,
				FanId = model.FanId,
				MaxBall = model.MaxBall,
				OqituvchiId = user!.Id
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Topshiriq qo'shildi";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Javoblar(int id)
		{
			var topshiriq = await _context.Topshiriqlar
				.Include(t => t.Javoblar).ThenInclude(j => j.Talaba)
				.FirstOrDefaultAsync(t => t.Id == id);
			return View(topshiriq);
		}

		[HttpPost]
		public async Task<IActionResult> Baholash(BaholashVM model)
		{
			var javob = await _context.TopshiriqJavoblari.FindAsync(model.JavobId);
			if (javob != null)
			{
				javob.Ball = model.Ball;
				javob.OqituvchiFikri = model.Fikr;
				javob.Tekshirilgan = true;
				await _context.SaveChangesAsync();
			}
			TempData["Muvaffaqiyat"] = "Baho qo'yildi";
			return RedirectToAction(nameof(Javoblar), new { id = javob?.TopshiriqId });
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var t = await _context.Topshiriqlar.FindAsync(id);
			if (t != null) { _context.Topshiriqlar.Remove(t); await _context.SaveChangesAsync(); }
			return RedirectToAction(nameof(Index));
		}
	}
}