using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.ViewModels;

namespace EduSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardVM
            {
                TalabalarSoni = await _context.Users.CountAsync(u => u.Rol == "Student"),
                OqituvchilarSoni = await _context.Users.CountAsync(u => u.Rol == "Teacher"),
                FanlarSoni = await _context.Fanlar.CountAsync(),
                FaolDarslarSoni = await _context.OnlineDarslar.CountAsync(d => d.FaolMi),
                YangiXabarlarSoni = await _context.AloqaXabarlari.CountAsync(x => !x.OqilganMi),
                BugundagiTestlar = await _context.Testlar.CountAsync(t =>
                    t.BoshlanishVaqti.Date <= DateTime.Today && t.TugashVaqti.Date >= DateTime.Today)
            };

            // Haftalik faollik
            for (int i = 6; i >= 0; i--)
            {
                var sana = DateTime.Today.AddDays(-i);
                var soni = await _context.AuditLoglari.CountAsync(l => l.Vaqt.Date == sana);
                vm.HaftalikFaollik.Add(new ChartData
                {
                    Label = sana.ToString("ddd"),
                    Value = soni
                });
            }

            // Fanlar bo'yicha qatnashish
            var fanlar = await _context.Fanlar.Include(f => f.Materiallar).Take(5).ToListAsync();
            foreach (var fan in fanlar)
            {
                vm.FanlarBoyichaQatnashish.Add(new ChartData
                {
                    Label = fan.Nomi.Length > 20 ? fan.Nomi[..20] + "..." : fan.Nomi,
                    Value = fan.Materiallar.Sum(m => m.KorishlarSoni)
                });
            }

            // Face ID urinishlari
            for (int i = 6; i >= 0; i--)
            {
                var sana = DateTime.Today.AddDays(-i);
                var muvaffaqiyatsiz = await _context.FaceIdLoglari
                    .CountAsync(l => l.Vaqt.Date == sana && !l.MosKeldi);
                vm.FaceIdUrinishlari.Add(new ChartData
                {
                    Label = sana.ToString("ddd"),
                    Value = muvaffaqiyatsiz
                });
            }

            // So'nggi harakatlar
            vm.SoʻnggiHarakatlar = await _context.AuditLoglari
                .Include(l => l.Foydalanuvchi)
                .OrderByDescending(l => l.Vaqt)
            .Take(10)
                .Select(l => new SonggiHarakat
                {
                    Foydalanuvchi = l.Foydalanuvchi != null ? l.Foydalanuvchi.FullName : "Noma'lum",
                    Harakat = l.Harakat,
                    Vaqt = l.Vaqt
                })
                .ToListAsync();

            return View(vm);
        }
    }
}
