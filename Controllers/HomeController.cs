using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.ViewModels;

namespace EduSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Fakultetlar = await _context.Fakultetlar
                .Include(f => f.Yonalishlar)
                .ToListAsync();

            ViewBag.Fanlar = await _context.Fanlar
                .Include(f => f.OqituvchiUser)
                .Include(f => f.Guruh)
                .Take(8)
                .ToListAsync();

            ViewBag.Yangiliklar = await _context.Yangiliklar
                .Where(y => y.FaolMi)
                .OrderByDescending(y => y.YaratilganVaqt)
                .Take(6)
                .ToListAsync();

            ViewBag.TalabalarSoni = await _context.Users.CountAsync(u => u.Rol == "Student");
            ViewBag.OqituvchilarSoni = await _context.Users.CountAsync(u => u.Rol == "Teacher");
            ViewBag.FanlarSoni = await _context.Fanlar.CountAsync();

            return View();
        }

        public async Task<IActionResult> Fanlar()
        {
            var fanlar = await _context.Fanlar
                .Include(f => f.OqituvchiUser)
                .Include(f => f.Guruh)
                    .ThenInclude(g => g != null ? g.Yonalish : null)
                .ToListAsync();
            return View(fanlar);
        }

        public async Task<IActionResult> Fakultetlar()
        {
            var fakultetlar = await _context.Fakultetlar
                .Include(f => f.Yonalishlar)
                    .ThenInclude(y => y.Guruhlar)
                .ToListAsync();
            return View(fakultetlar);
        }

        public async Task<IActionResult> Yangiliklar()
        {
            var yangiliklar = await _context.Yangiliklar
                .Where(y => y.FaolMi)
                .OrderByDescending(y => y.YaratilganVaqt)
                .ToListAsync();
            return View(yangiliklar);
        }

        public IActionResult Qollanma()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Aloqa()
        {
            return View(new AloqaVM());
        }

        [HttpPost]
        public async Task<IActionResult> Aloqa(AloqaVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var xabar = new Models.Entities.AloqaXabar
            {
                Ism = model.Ism,
                Email = model.Email,
                Xabar = model.Xabar
            };
            _context.AloqaXabarlari.Add(xabar);
            await _context.SaveChangesAsync();

            TempData["Muvaffaqiyat"] = "Xabaringiz muvaffaqiyatli yuborildi! Tez orada javob beramiz.";
            return RedirectToAction(nameof(Aloqa));
        }

        public IActionResult Haqimizda()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
