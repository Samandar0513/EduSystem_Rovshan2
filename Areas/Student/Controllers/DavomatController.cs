using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;

namespace EduSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class DavomatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DavomatController(AppDbContext context, UserManager<ApplicationUser> um)
        {
            _context = context;
            _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var davomatlar = await _context.Davomatlar
                .Include(d => d.Fan)
                .Where(d => d.TalabaId == user!.Id)
                .OrderByDescending(d => d.Sana)
                .ToListAsync();

            var jami = davomatlar.Count;
            var keldi = davomatlar.Count(d => d.Keldi);
            ViewBag.DavomatFoiz = jami > 0 ? Math.Round((double)keldi / jami * 100, 1) : 0;
            ViewBag.Jami = jami;
            ViewBag.Keldi = keldi;
            ViewBag.Kelmadi = jami - keldi;

            return View(davomatlar);
        }
    }
}