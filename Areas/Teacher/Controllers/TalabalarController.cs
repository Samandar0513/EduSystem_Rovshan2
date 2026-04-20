using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;

namespace EduSystem.Areas.Teacher.Controllers
{
	[Area("Teacher")]
	[Authorize(Roles = "Teacher")]
	public class TalabalarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public TalabalarController(AppDbContext context, UserManager<ApplicationUser> um)
		{
			_context = context;
			_userManager = um;
		}

		public async Task<IActionResult> Index(int? fanId)
		{
			var user = await _userManager.GetUserAsync(User);
			ViewBag.Fanlar = await _context.Fanlar.Where(f => f.OqituvchiId == user!.Id).ToListAsync();
			if (!fanId.HasValue) return View(new List<ApplicationUser>());

			var fan = await _context.Fanlar.Include(f => f.Guruh)
				.ThenInclude(g => g != null ? g.Talabalar : null)
				.FirstOrDefaultAsync(f => f.Id == fanId);

			ViewBag.FanId = fanId;
			ViewBag.FanNomi = fan?.Nomi;
			return View(fan?.Guruh?.Talabalar ?? new List<ApplicationUser>());
		}

		public async Task<IActionResult> Profil(string id, int? fanId)
		{
			var talaba = await _context.Users.FindAsync(id);
			if (talaba == null) return NotFound();
			ViewBag.Baholar = await _context.Baholar.Include(b => b.Fan)
				.Where(b => b.TalabaId == id).ToListAsync();
			ViewBag.Davomatlar = await _context.Davomatlar.Include(d => d.Fan)
				.Where(d => d.TalabaId == id).ToListAsync();
			return View(talaba);
		}
	}
}