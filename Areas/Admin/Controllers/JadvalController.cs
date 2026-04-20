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
    public class JadvalController : Controller
    {
        private readonly AppDbContext _context;
        public JadvalController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var jadval = await _context.DarsJadvallari
                .Include(d => d.Fan).ThenInclude(f => f.OqituvchiUser)
                .Include(d => d.Guruh)
                .ToListAsync();
            return View(jadval);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Fanlar = await _context.Fanlar.ToListAsync();
            ViewBag.Guruhlar = await _context.Guruhlar.ToListAsync();
            return View(new DarsJadvaliCreateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(DarsJadvaliCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Fanlar = await _context.Fanlar.ToListAsync();
                ViewBag.Guruhlar = await _context.Guruhlar.ToListAsync();
                return View(model);
            }
            _context.DarsJadvallari.Add(new DarsJadvali
            {
                FanId = model.FanId,
                GuruhId = model.GuruhId,
                Kun = model.Kun,
                BoshlanishVaqti = model.BoshlanishVaqti,
                TugashVaqti = model.TugashVaqti,
                Xona = model.Xona,
                Turi = model.Turi
            });
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Dars jadvali qo'shildi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var j = await _context.DarsJadvallari.FindAsync(id);
            if (j != null) { _context.DarsJadvallari.Remove(j); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}