using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FaceIDController : Controller
    {
        private readonly AppDbContext _context;
        public FaceIDController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var loglar = await _context.FaceIdLoglari
                .Include(l => l.Talaba)
                .Include(l => l.Test)
                .OrderByDescending(l => l.Vaqt)
                .ToListAsync();
            ViewBag.JamiUrinishlar = loglar.Count;
            ViewBag.MuvaffaqiyatsizUrinishlar = loglar.Count(l => !l.MosKeldi);
            ViewBag.MuvaffaqiyatliUrinishlar = loglar.Count(l => l.MosKeldi);
            return View(loglar);
        }

        public async Task<IActionResult> Shubhali()
        {
            var loglar = await _context.FaceIdLoglari
                .Include(l => l.Talaba)
                .Include(l => l.Test)
                .Where(l => !l.MosKeldi)
                .OrderByDescending(l => l.Vaqt)
                .ToListAsync();
            return View(loglar);
        }
    }
}