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
	public class MateriallarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly IWebHostEnvironment _env;

		public MateriallarController(AppDbContext context, UserManager<ApplicationUser> um, IWebHostEnvironment env)
		{
			_context = context;
			_userManager = um;
			_env = env;
		}

		public async Task<IActionResult> Index(int? fanId)
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			var q = _context.DarsMateriallari.Include(m => m.Fan).AsQueryable();
			if (fanId.HasValue) q = q.Where(m => m.FanId == fanId);
			else q = q.Where(m => m.Fan.OqituvchiId == user!.Id);
			ViewBag.FanId = fanId;
			return View(await q.ToListAsync());
		}

		public async Task<IActionResult> Create()
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			return View(new MaterialCreateVM());
		}

		[HttpPost]
		public async Task<IActionResult> Create(MaterialCreateVM model)
		{
			var user = await _userManager.GetUserAsync(User);
			if (!ModelState.IsValid)
			{
				ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
				return View(model);
			}
			var material = new DarsMateriali
			{
				Sarlavha = model.Sarlavha,
				Turi = model.Turi,
				VideoUrl = model.VideoUrl,
				Mazmun = model.Mazmun,
				FanId = model.FanId,
				YuklaganId = user!.Id
			};
			if (model.Fayl != null)
			{
				var uploads = Path.Combine(_env.WebRootPath, "uploads", "materials");
				Directory.CreateDirectory(uploads);
				var fn = Guid.NewGuid() + Path.GetExtension(model.Fayl.FileName);
				using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
				await model.Fayl.CopyToAsync(s);
				material.FaylUrl = "/uploads/materials/" + fn;
			}
			_context.DarsMateriallari.Add(material);
			await _context.SaveChangesAsync();
			TempData["Muvaffaqiyat"] = "Material qo'shildi";
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			var m = await _context.DarsMateriallari.FindAsync(id);
			if (m != null) { _context.DarsMateriallari.Remove(m); await _context.SaveChangesAsync(); }
			return RedirectToAction(nameof(Index));
		}
	}
}