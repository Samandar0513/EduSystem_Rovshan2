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
	public class DashboardController : Controller
	{
		private readonly AppDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public DashboardController(AppDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var user = await _userManager.GetUserAsync(User);
			var vm = new TeacherDashboardVM
			{
				OqitayotganFanlar = await _context.Fanlar
					.Include(f => f.Guruh)
					.Where(f => f.OqituvchiId == user!.Id).ToListAsync(),
				BugundagiDarslar = await _context.OnlineDarslar
					.Where(d => d.OqituvchiId == user!.Id && d.BoshlanishVaqti.Date == DateTime.Today)
					.ToListAsync(),
				KutilayotganTopshiriqlar = await _context.Topshiriqlar
					.Include(t => t.Fan)
					.Where(t => t.OqituvchiId == user!.Id && t.Deadline >= DateTime.Now)
					.OrderBy(t => t.Deadline).Take(5).ToListAsync(),
				SoʻnggiElonlar = await _context.Elonlar
					.Where(e => e.MualllifId == user!.Id)
					.OrderByDescending(e => e.YaratilganVaqt).Take(5).ToListAsync()
			};
			vm.JamiTalabalar = vm.OqitayotganFanlar
				.Select(f => f.GuruhId).Distinct().Count();
			return View(vm);
		}
	}
}