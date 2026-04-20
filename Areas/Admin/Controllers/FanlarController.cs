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
    public class FanlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FanlarController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context; _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var fanlar = await _context.Fanlar
                .Include(f => f.OqituvchiUser)
                .Include(f => f.Guruh).ThenInclude(g => g != null ? g.Yonalish : null)
                .Include(f => f.Materiallar)
                .ToListAsync();
            return View(fanlar);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Oqituvchilar = await _context.Users.Where(u => u.Rol == "Teacher").ToListAsync();
            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            return View(new FanCreateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(FanCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Oqituvchilar = await _context.Users.Where(u => u.Rol == "Teacher").ToListAsync();
                ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
                return View(model);
            }
            var fan = new Fan
            {
                Nomi = model.Nomi,
                Kodi = model.Kodi,
                Kredit = model.Kredit,
                Semestr = model.Semestr,
                Turi = model.Turi,
                OqituvchiId = model.OqituvchiId,
                GuruhId = model.GuruhId,
                Tavsif = model.Tavsif
            };
            if (model.Rasm != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "img");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Rasm.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Rasm.CopyToAsync(s);
                fan.RasmUrl = "/img/" + fn;
            }
            _context.Fanlar.Add(fan);
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Fan qo'shildi";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var fan = await _context.Fanlar.FindAsync(id);
            if (fan == null) return NotFound();
            ViewBag.Oqituvchilar = await _context.Users.Where(u => u.Rol == "Teacher").ToListAsync();
            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            return View(new FanEditVM
            {
                Id = fan.Id,
                Nomi = fan.Nomi,
                Kodi = fan.Kodi,
                Kredit = fan.Kredit,
                Semestr = fan.Semestr,
                Turi = fan.Turi,
                OqituvchiId = fan.OqituvchiId,
                GuruhId = fan.GuruhId,
                Tavsif = fan.Tavsif,
                MavjudRasmUrl = fan.RasmUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, FanEditVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Oqituvchilar = await _context.Users.Where(u => u.Rol == "Teacher").ToListAsync();
                ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
                return View(model);
            }
            var fan = await _context.Fanlar.FindAsync(id);
            if (fan == null) return NotFound();
            fan.Nomi = model.Nomi; fan.Kodi = model.Kodi; fan.Kredit = model.Kredit;
            fan.Semestr = model.Semestr; fan.Turi = model.Turi; fan.OqituvchiId = model.OqituvchiId;
            fan.GuruhId = model.GuruhId; fan.Tavsif = model.Tavsif;
            if (model.Rasm != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "img");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Rasm.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Rasm.CopyToAsync(s);
                fan.RasmUrl = "/img/" + fn;
            }
            await _context.SaveChangesAsync();
            TempData["Muvaffaqiyat"] = "Fan yangilandi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fan = await _context.Fanlar.FindAsync(id);
            if (fan != null) { _context.Fanlar.Remove(fan); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}