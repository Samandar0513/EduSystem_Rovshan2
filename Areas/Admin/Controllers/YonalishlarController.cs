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
    public class YonalishlarController : Controller
    {
        private readonly AppDbContext _context;

        public YonalishlarController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var y = await _context.Yonalishlar
                .Include(x => x.Fakultet)
                .ToListAsync();

            return View(y);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Fakultetlar = await _context.Fakultetlar.ToListAsync();
            return View(new YonalishCreateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(YonalishCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Fakultetlar = await _context.Fakultetlar.ToListAsync();
                return View(model);
            }

            _context.Yonalishlar.Add(new Yonalish
            {
                Nomi = model.Nomi,
                Kodi = model.Kodi,
                FakultetId = model.FakultetId,
                Tavsif = model.Tavsif
            });

            await _context.SaveChangesAsync();

            TempData["Muvaffaqiyat"] = "Yo'nalish qo'shildi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var y = await _context.Yonalishlar.FindAsync(id);

            if (y != null)
            {
                _context.Yonalishlar.Remove(y);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}