using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AloqaController : Controller
    {
        private readonly AppDbContext _context;
        public AloqaController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var xabarlar = await _context.AloqaXabarlari
                .OrderByDescending(x => x.YuborilganVaqt)
                .ToListAsync();
            return View(xabarlar);
        }

        public async Task<IActionResult> Details(int id)
        {
            var x = await _context.AloqaXabarlari.FindAsync(id);
            if (x == null) return NotFound();
            x.OqilganMi = true;
            await _context.SaveChangesAsync();
            return View(x);
        }

        [HttpPost]
        public async Task<IActionResult> Spam(int id)
        {
            var x = await _context.AloqaXabarlari.FindAsync(id);
            if (x != null) { x.SpamMi = true; await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var x = await _context.AloqaXabarlari.FindAsync(id);
            if (x != null) { _context.AloqaXabarlari.Remove(x); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}