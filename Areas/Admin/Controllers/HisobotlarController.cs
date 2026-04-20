using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EduSystem.Models;
using EduSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HisobotlarController : Controller
    {
        private readonly AppDbContext _context;
        public HisobotlarController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.Fanlar = await _context.Fanlar.ToListAsync();
            ViewBag.Guruhlar = await _context.Guruhlar.ToListAsync();
            return View(new HisobotVM());
        }

        [HttpPost]
        public async Task<IActionResult> Index(HisobotVM model)
        {
            ViewBag.Fanlar = await _context.Fanlar.ToListAsync();
            ViewBag.Guruhlar = await _context.Guruhlar.ToListAsync();

            if (model.Turi == "Baholar")
            {
                var q = _context.Baholar.Include(b => b.Talaba).Include(b => b.Fan).AsQueryable();
                if (model.FanId.HasValue) q = q.Where(b => b.FanId == model.FanId);
                if (model.BoshlanishSana.HasValue) q = q.Where(b => b.Sana >= model.BoshlanishSana);
                if (model.TugashSana.HasValue) q = q.Where(b => b.Sana <= model.TugashSana);
                ViewBag.Baholar = await q.ToListAsync();
            }
            else if (model.Turi == "Davomat")
            {
                var q = _context.Davomatlar.Include(d => d.Talaba).Include(d => d.Fan).AsQueryable();
                if (model.FanId.HasValue) q = q.Where(d => d.FanId == model.FanId);
                ViewBag.Davomatlar = await q.ToListAsync();
            }

            return View(model);
        }
    }
}