using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GuruhlarController : Controller
    {
        private readonly AppDbContext _context;

        public GuruhlarController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var guruhlar = await _context.Guruhlar
                .Include(g => g.Yonalish)
                    .ThenInclude(y => y.Fakultet)
                .Include(g => g.Talabalar)
                .ToListAsync();

            return View(guruhlar);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Yonalishlar = await _context.Yonalishlar
                .Include(y => y.Fakultet)
                .ToListAsync();

            return View(new GuruhCreateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(GuruhCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Yonalishlar = await _context.Yonalishlar
                    .Include(y => y.Fakultet)
                    .ToListAsync();

                return View(model);
            }

            _context.Guruhlar.Add(new Guruh
            {
                Nomi = model.Nomi,
                YonalishId = model.YonalishId,
                Kurs = model.Kurs,
                Semestr = model.Semestr
            });

            await _context.SaveChangesAsync();

            TempData["Muvaffaqiyat"] = "Guruh yaratildi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var g = await _context.Guruhlar.FindAsync(id);

            if (g != null)
            {
                _context.Guruhlar.Remove(g);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Talabalar(int id)
        {
            var guruh = await _context.Guruhlar
                .Include(g => g.Talabalar)
                .Include(g => g.Yonalish)
                .FirstOrDefaultAsync(g => g.Id == id);

            return View(guruh);
        }
    }
}