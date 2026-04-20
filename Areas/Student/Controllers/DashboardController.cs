using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(AppDbContext context, UserManager<ApplicationUser> um)
        {
            _context = context;
            _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            int? guruhId = user!.GuruhId;

            var vm = new StudentDashboardVM();

            if (guruhId.HasValue)
            {
                vm.BugundagiDarslar = await _context.DarsJadvallari
                    .Include(d => d.Fan).ThenInclude(f => f.OqituvchiUser)
                    .Where(d => d.GuruhId == guruhId && d.Kun == DateTime.Now.ToString("dddd"))
                    .ToListAsync();

                vm.YaqinDeadlineTopshiriqlar = await _context.Topshiriqlar
                    .Include(t => t.Fan)
                    .Where(t => t.Fan.GuruhId == guruhId && t.Deadline >= DateTime.Now)
                    .OrderBy(t => t.Deadline).Take(5).ToListAsync();
            }

            vm.SoʻnggiElonlar = await _context.Elonlar
                .OrderByDescending(e => e.YaratilganVaqt).Take(5).ToListAsync();

            vm.SoʻnggiNatijalar = await _context.Baholar
                .Include(b => b.Fan)
                .Where(b => b.TalabaId == user.Id)
                .OrderByDescending(b => b.Sana).Take(5).ToListAsync();

            var jami = await _context.Davomatlar.CountAsync(d => d.TalabaId == user.Id);
            var keldi = await _context.Davomatlar.CountAsync(d => d.TalabaId == user.Id && d.Keldi);
            vm.UmumiyDavomat = jami > 0 ? Math.Round((double)keldi / jami * 100, 1) : 100;

            vm.AITavsiyalar = new List<string>
            {
                "Dasturlash asoslari fanini ko'proq o'rganing - natijalaringiz past",
                "Ma'lumotlar bazasi fanida faolroq qatnashing",
                "Ingliz tili fanidagi topshiriqlarni vaqtida topshiring"
            };

            return View(vm);
        }
    }
}