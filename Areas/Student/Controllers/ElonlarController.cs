using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;

namespace EduSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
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
            if (user == null)
                return RedirectToAction("Login", "Account");

            int? guruhId = user.GuruhId;

            var elonlar = await _context.Elonlar
                .Include(e => e.Mualllif)
                .Include(e => e.Fan)
                .Where(e => e.FanId == null ||
                    (guruhId.HasValue && e.Fan != null && e.Fan.GuruhId == guruhId))
                .OrderByDescending(e => e.YaratilganVaqt)
                .ToListAsync();

            return View(elonlar);
        }
    }
}