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
    public class MateriallarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MateriallarController(AppDbContext context, UserManager<ApplicationUser> um)
        {
            _context = context;
            _userManager = um;
        }

        public async Task<IActionResult> Index(int? fanId)
        {
            var user = await _userManager.GetUserAsync(User);
            int? guruhId = user!.GuruhId;
            ViewBag.Fanlar = guruhId.HasValue
                ? await _context.Fanlar.Where(f => f.GuruhId == guruhId).ToListAsync()
                : new List<Fan>();

            var q = _context.DarsMateriallari.Include(m => m.Fan)
                .Include(m => m.Yuklagan).AsQueryable();
            if (fanId.HasValue) q = q.Where(m => m.FanId == fanId);
            else if (guruhId.HasValue) q = q.Where(m => m.Fan.GuruhId == guruhId);
            ViewBag.FanId = fanId;
            return View(await q.ToListAsync());
        }

        public async Task<IActionResult> Korish(int id)
        {
            var m = await _context.DarsMateriallari.Include(x => x.Fan).FirstOrDefaultAsync(x => x.Id == id);
            if (m == null) return NotFound();
            m.KorishlarSoni++;
            await _context.SaveChangesAsync();
            return View(m);
        }
    }
}