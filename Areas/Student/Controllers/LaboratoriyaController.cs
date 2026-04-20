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
    public class LaboratoriyaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public LaboratoriyaController(AppDbContext context, UserManager<ApplicationUser> um, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = um;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            int? guruhId = user.GuruhId;

            var ishlar = guruhId.HasValue
                ? await _context.LaboratoriyaIshlari
                    .Include(l => l.Fan)
                    .Include(l => l.Javoblar.Where(j => j.TalabaId == user.Id))
                    .Where(l => l.Fan != null && l.Fan.GuruhId == guruhId) // 🔥 xavfsiz
                    .ToListAsync()
                : new List<LaboratoriyaIshi>();

            return View(ishlar);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var ish = await _context.LaboratoriyaIshlari
                .Include(l => l.Fan)
                .Include(l => l.Javoblar.Where(j => j.TalabaId == user!.Id))
                .FirstOrDefaultAsync(l => l.Id == id);
            if (ish == null) return NotFound();
            return View(ish);
        }

        [HttpPost]
        public async Task<IActionResult> Topshirish(LaboratoriyaJavobVM model)
        {
            var user = await _userManager.GetUserAsync(User);
            var javob = new LaboratoriyaJavob
            {
                LaboratoriyaIshiId = model.LaboratoriyaIshiId,
                TalabaId = user!.Id,
                Natija = model.Natija,
                KodMazmuniYaFaylUrl = model.KodMazmuniYaFaylUrl
            };
            if (model.Fayl != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads", "lab");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Fayl.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Fayl.CopyToAsync(s);
                javob.KodMazmuniYaFaylUrl = "/uploads/lab/" + fn;
            }
            _context.LaboratoriyaJavoblari.Add(javob);
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Laboratoriya ishi topshirildi!";
            return RedirectToAction(nameof(Index));
        }
    }
}