using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FoydalanuvchilarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public FoydalanuvchilarController(AppDbContext context,
            UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _context = context; _userManager = userManager; _env = env;
        }

        public async Task<IActionResult> Index(string? rol, string? q)
        {
            var query = _context.Users.Include(u => u.Guruh).AsQueryable();
            if (!string.IsNullOrEmpty(rol)) query = query.Where(u => u.Rol == rol);
            if (!string.IsNullOrEmpty(q))
                query = query.Where(u => u.Ism.Contains(q) || u.Familiya.Contains(q) || u.UserName.Contains(q));
            ViewBag.Rol = rol; ViewBag.Q = q;
            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            return View(new FoydalanuvchiCreateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(FoydalanuvchiCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
                return View(model);
            }
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                Ism = model.Ism,
                Familiya = model.Familiya,
                Rol = model.Rol,
                GuruhId = model.GuruhId,
                TelegramId = model.TelegramId,
                EmailConfirmed = true
            };
            if (model.Rasm != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "img", "users");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Rasm.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Rasm.CopyToAsync(s);
                user.RasmUrl = "/img/users/" + fn;
            }
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Rol);
                TempData["Muvaffaqiyat"] = "Foydalanuvchi qo'shildi";
                return RedirectToAction(nameof(Index));
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            int? guruhId = user.GuruhId;
            return View(new FoydalanuvchiEditVM
            {
                Id = user.Id,
                Ism = user.Ism,
                Familiya = user.Familiya,
                Email = user.Email ?? "",
                Rol = user.Rol,
                GuruhId = guruhId,
                TelegramId = user.TelegramId,
                IsBlocked = user.IsBlocked,
                MavjudRasmUrl = user.RasmUrl
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(FoydalanuvchiEditVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
                return View(model);
            }
            var user = await _context.Users.FindAsync(model.Id);
            if (user == null) return NotFound();
            user.Ism = model.Ism; user.Familiya = model.Familiya; user.Email = model.Email;
            user.Rol = model.Rol; user.GuruhId = model.GuruhId;
            user.TelegramId = model.TelegramId; user.IsBlocked = model.IsBlocked;
            if (model.Rasm != null)
            {
                var uploads = Path.Combine(_env.WebRootPath, "img", "users");
                Directory.CreateDirectory(uploads);
                var fn = Guid.NewGuid() + Path.GetExtension(model.Rasm.FileName);
                using var s = new FileStream(Path.Combine(uploads, fn), FileMode.Create);
                await model.Rasm.CopyToAsync(s);
                user.RasmUrl = "/img/users/" + fn;
            }
            await _userManager.UpdateAsync(user);
            TempData["Muvaffaqiyat"] = "Foydalanuvchi yangilandi";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Bloklash(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsBlocked = !user.IsBlocked;
                await _userManager.UpdateAsync(user);
                TempData["Muvaffaqiyat"] = user.IsBlocked ? "Bloklandi" : "Faollashtirildi";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null) await _userManager.DeleteAsync(user);
            TempData["Muvaffaqiyat"] = "O'chirildi";
            return RedirectToAction(nameof(Index));
        }
    }
}