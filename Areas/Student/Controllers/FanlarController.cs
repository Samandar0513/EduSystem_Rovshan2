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
    public class FanlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FanlarController(AppDbContext context, UserManager<ApplicationUser> um)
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

            var fanlar = guruhId.HasValue
                ? await _context.Fanlar
                    .Include(f => f.OqituvchiUser)
                    .Where(f => f.GuruhId == guruhId)
                    .ToListAsync()
                : new List<Fan>();

            return View(fanlar);
        }

        public async Task<IActionResult> Details(int id)
        {
            var fan = await _context.Fanlar
                .Include(f => f.OqituvchiUser)
                .Include(f => f.Materiallar)
                .Include(f => f.Topshiriqlar)
                .Include(f => f.Testlar)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (fan == null) return NotFound();
            return View(fan);
        }
    }
}