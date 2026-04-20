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
    public class TopshiriqlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public TopshiriqlarController(AppDbContext context, UserManager<ApplicationUser> um, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = um;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            int? guruhId = user!.GuruhId;
            var topshiriqlar = guruhId.HasValue
                ? await _context.Topshiriqlar.Include(t => t.Fan)
                    .Include(t => t.Javoblar.Where(j => j.TalabaId == user.Id))
                    .Where(t => t.Fan.GuruhId == guruhId)
                    .OrderBy(t => t.Deadline).ToListAsync()
                : new List<Topshiriq>();
            return View(topshiriqlar);
        }

        public async Task<IActionResult> Details(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var t = await _context.Topshiriqlar.Include(x => x.Fan)
                .Include(x => x.Javoblar.Where(j => j.TalabaId == user!.Id))
                .FirstOrDefaultAsync(x => x.Id == id);
            if (t == null) return NotFound();
            return View(t);
        }

        [HttpPost]
        public async Task<IActionResult> Topshirish(TopshiriqJavobVM model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!ModelState.IsValid) return RedirectToAction(nameof(Details), new { id = model.TopshiriqId });

            var javob = new TopshiriqJavob
            {
                TopshiriqId = model.TopshiriqId,
                TalabaId = user!.Id,
                Izoh = model.Izoh
            };
            if (model.Fayl != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads", "topshiriqlar");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Fayl.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Fayl.CopyToAsync(s);
                javob.FaylUrl = "/uploads/topshiriqlar/" + fn;
            }
            _context.TopshiriqJavoblari.Add(javob);
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Topshiriq muvaffaqiyatli yuborildi!";
            return RedirectToAction(nameof(Index));
        }
    }
}