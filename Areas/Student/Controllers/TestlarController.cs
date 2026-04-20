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
    public class TestlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TestlarController(AppDbContext context, UserManager<ApplicationUser> um)
        {
            _context = context;
            _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            int? guruhId = user!.GuruhId;
            var testlar = guruhId.HasValue
                ? await _context.Testlar.Include(t => t.Fan)
                    .Include(t => t.Natijalar.Where(n => n.TalabaId == user.Id))
                    .Where(t => t.Fan.GuruhId == guruhId)
                    .ToListAsync()
                : new List<Test>();
            return View(testlar);
        }

        public async Task<IActionResult> Boshlash(int id)
        {
            var test = await _context.Testlar.Include(t => t.Fan).FirstOrDefaultAsync(t => t.Id == id);
            if (test == null) return NotFound();
            ViewBag.Test = test;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FaceIdTasdiqlash(int testId, bool mosKeldi)
        {
            var user = await _userManager.GetUserAsync(User);
            _context.FaceIdLoglari.Add(new FaceIdLog
            {
                TalabaId = user!.Id,
                TestId = testId,
                MosKeldi = mosKeldi,
                IpManzil = HttpContext.Connection.RemoteIpAddress?.ToString()
            });
            await _context.SaveChangesAsync();

            if (!mosKeldi)
            {
                TempData["Xato"] = "Yuz tanib bo'lmadi. Test bloklanmoqda.";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Ishlash), new { id = testId });
        }

        public async Task<IActionResult> Ishlash(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var test = await _context.Testlar
                .Include(t => t.Savollar).ThenInclude(s => s.Javoblar)
                .Include(t => t.Fan)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (test == null) return NotFound();

            if (DateTime.Now < test.BoshlanishVaqti || DateTime.Now > test.TugashVaqti)
            {
                TempData["Xato"] = "Test vaqti tugagan yoki hali boshlanmagan.";
                return RedirectToAction(nameof(Index));
            }

            return View(new TestIslashVM { Test = test, Savollar = test.Savollar });
        }

        [HttpPost]
        public async Task<IActionResult> Topshirish(int testId, Dictionary<int, int> javoblar)
        {
            var user = await _userManager.GetUserAsync(User);
            var test = await _context.Testlar
                .Include(t => t.Savollar).ThenInclude(s => s.Javoblar)
                .FirstOrDefaultAsync(t => t.Id == testId);
            if (test == null) return NotFound();

            int ball = 0, maxBall = test.Savollar.Sum(s => s.Ball);
            foreach (var savol in test.Savollar)
            {
                if (javoblar.TryGetValue(savol.Id, out int javobId))
                {
                    var togriJavob = savol.Javoblar.FirstOrDefault(j => j.TogriBi);
                    if (togriJavob?.Id == javobId) ball += savol.Ball;
                }
            }

            _context.TestNatijalari.Add(new TestNatija
            {
                TestId = testId,
                TalabaId = user!.Id,
                Ball = ball,
                MaxBall = maxBall,
                BoshlanganVaqt = DateTime.Now.AddMinutes(-test.VaqtDaqiqa),
                TugaganVaqt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Natija), new { testId, ball, maxBall });
        }

        public IActionResult Natija(int testId, int ball, int maxBall)
        {
            ViewBag.TestId = testId;
            ViewBag.Ball = ball;
            ViewBag.MaxBall = maxBall;
            ViewBag.Foiz = maxBall > 0 ? Math.Round((double)ball / maxBall * 100, 1) : 0;
            return View();
        }
    }
}