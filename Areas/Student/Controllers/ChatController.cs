using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(AppDbContext context, UserManager<ApplicationUser> um)
        {
            _context = context;
            _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            int? guruhId = user!.GuruhId;

            var oqituvchilar = guruhId.HasValue
                ? await _context.Fanlar
                    .Where(f => f.GuruhId == guruhId && f.OqituvchiId != null)
                    .Select(f => f.OqituvchiUser)
                    .Distinct().ToListAsync()
                : new List<ApplicationUser?>();
            return View(oqituvchilar.Where(o => o != null).ToList());
        }

        public async Task<IActionResult> Suhbat(string userId)
        {
            var user = await _userManager.GetUserAsync(User);
            var boshqa = await _userManager.FindByIdAsync(userId);
            if (boshqa == null) return NotFound();

            var xabarlar = await _context.ChatXabarlari
                .Where(x => (x.JonatuvchiId == user!.Id && x.QabulluvchiId == userId)
                    || (x.JonatuvchiId == userId && x.QabulluvchiId == user!.Id))
                .OrderBy(x => x.Vaqt).ToListAsync();

            foreach (var x in xabarlar.Where(x => x.QabulluvchiId == user!.Id && !x.OqilganMi))
                x.OqilganMi = true;
            await _context.SaveChangesAsync();

            return View(new ChatVM
            {
                UserId = boshqa.Id,
                UserName = boshqa.UserName ?? "",
                FullName = boshqa.FullName,
                Xabarlar = xabarlar
            });
        }

        [HttpPost]
        public async Task<IActionResult> Yuborish(string qabulluvchiId, string matn)
        {
            var user = await _userManager.GetUserAsync(User);
            _context.ChatXabarlari.Add(new ChatXabar
            {
                JonatuvchiId = user!.Id,
                QabulluvchiId = qabulluvchiId,
                Matn = matn
            });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Suhbat), new { userId = qabulluvchiId });
        }
    }
}