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
    public class FakultetlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public FakultetlarController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var fakultetlar = await _context.Fakultetlar
                .Include(f => f.Yonalishlar)
                    .ThenInclude(y => y.Guruhlar)
                .ToListAsync();
            return View(fakultetlar);
        }

        public IActionResult Create() => View(new FakultetCreateVM());

        [HttpPost]
        public async Task<IActionResult> Create(FakultetCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var f = new Fakultet
            {
                Nomi = model.Nomi,
                Dekani = model.Dekani,
                Tavsif = model.Tavsif
            };

            if (model.Rasm != null)
                f.RasmUrl = await SaveFile(model.Rasm, "img");

            _context.Fakultetlar.Add(f);
            await _context.SaveChangesAsync();

            TempData["Muvaffaqiyat"] = "Fakultet qo'shildi";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var f = await _context.Fakultetlar.FindAsync(id);
            if (f == null) return NotFound();

            return View(new FakultetCreateVM
            {
                Nomi = f.Nomi,
                Dekani = f.Dekani,
                Tavsif = f.Tavsif
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, FakultetCreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var f = await _context.Fakultetlar.FindAsync(id);
            if (f == null) return NotFound();

            f.Nomi = model.Nomi;
            f.Dekani = model.Dekani;
            f.Tavsif = model.Tavsif;

            if (model.Rasm != null)
                f.RasmUrl = await SaveFile(model.Rasm, "img");

            await _context.SaveChangesAsync();

            TempData["Muvaffaqiyat"] = "Fakultet yangilandi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var f = await _context.Fakultetlar.FindAsync(id);
            if (f != null)
            {
                _context.Fakultetlar.Remove(f);
                await _context.SaveChangesAsync();
            }

            TempData["Muvaffaqiyat"] = "Fakultet o'chirildi";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            var uploads = Path.Combine(_env.WebRootPath, folder);
            Directory.CreateDirectory(uploads);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/{folder}/{fileName}";
        }
    }
}