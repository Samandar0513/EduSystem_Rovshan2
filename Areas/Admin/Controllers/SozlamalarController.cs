using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduSystem.Models;
using EduSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SozlamalarController : Controller
    {
        private readonly AppDbContext _context;
        public SozlamalarController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var sozlamalar = await _context.TizimSozlamalari.ToListAsync();
            return View(sozlamalar);
        }

        [HttpPost]
        public async Task<IActionResult> Saqlash(string kalit, string? qiymat)
        {
            var s = await _context.TizimSozlamalari.FirstOrDefaultAsync(x => x.Kalit == kalit);
            if (s != null) { s.Qiymat = qiymat; s.OzgartirilganVaqt = DateTime.Now; }
            else _context.TizimSozlamalari.Add(new TizimSozlama { Kalit = kalit, Qiymat = qiymat });
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Sozlama saqlandi";
            return RedirectToAction(nameof(Index));
        }
    }
}