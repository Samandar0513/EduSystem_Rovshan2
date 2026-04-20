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
	public class FanlarController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public FanlarController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var fanlar = await _context.Fanlar
				.Include(f => f.Guruh).ThenInclude(g => g != null ? g.Yonalish : null)
				.Include(f => f.Materiallar)
				.Where(f => f.OqituvchiId == user!.Id)
				.ToListAsync();
			return View(fanlar);
		}

		public async Task<IActionResult> Details(int id)
		{
			var fan = await _context.Fanlar
				.Include(f => f.Materiallar)
				.Include(f => f.Topshiriqlar)
				.Include(f => f.Testlar)
				.Include(f => f.Guruh).ThenInclude(g => g != null ? g.Talabalar : null)
				.FirstOrDefaultAsync(f => f.Id == id);
			if (fan == null) return NotFound();
			return View(fan);
		}
	}
}