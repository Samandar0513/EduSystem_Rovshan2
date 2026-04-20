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
	public class OnlineDarsController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public OnlineDarsController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var darslar = await _context.OnlineDarslar
				.Include(d => d.Fan)
				.Where(d => d.OqituvchiId == user!.Id)
				.OrderByDescending(d => d.BoshlanishVaqti)
				.ToListAsync();
			return View(darslar);
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new OnlineDarsCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(OnlineDarsCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			_context.OnlineDarslar.Add(new OnlineDars
			{
				Sarlavha = model.Sarlavha,
				FanId = model.FanId,
				ZoomYakiMeetLink = model.ZoomYakiMeetLink,
				BoshlanishVaqti = model.BoshlanishVaqti,
				OqituvchiId = user!.Id
			});
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Online dars qo'shildi";
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> FaolQil(int id)
		{
			var d = await _context.OnlineDarslar.FindAsync(id);
			if (d != null) { d.FaolMi = !d.FaolMi; await _context.SaveChangesAsync(); }
			return RedirectToAction(nameof(Index));
		}
	}
}