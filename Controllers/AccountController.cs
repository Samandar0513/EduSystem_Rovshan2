using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;
using EduSystem.Models.ViewModels;

namespace EduSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly AppDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, AppDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName)
                       ?? await _userManager.FindByEmailAsync(model.UserName);

            if (user == null)
            {
                ModelState.AddModelError("", "Login yoki parol noto'g'ri");
                return View(model);
            }

            if (user.IsBlocked)
            {
                ModelState.AddModelError("", "Sizning hisobingiz bloklangan. Admin bilan bog'laning.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(user, model.Password,
                model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // Log IP
                var log = new AuditLog
                {
                    FoydalanuvchiId = user.Id,
                    Harakat = "Tizimga kirdi",
                    IpManzil = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                _context.AuditLoglari.Add(log);
                await _context.SaveChangesAsync();

                return RedirectToRoleDashboard(user.Rol, model.ReturnUrl);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Hisobingiz vaqtincha bloklandi. 5 daqiqadan so'ng urinib ko'ring.");
                return View(model);
            }

            ModelState.AddModelError("", "Login yoki parol noto'g'ri");
            return View(model);
        }

        private IActionResult RedirectToRoleDashboard(string rol, string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return rol switch
            {
                "Admin" => RedirectToAction("Index", "Dashboard", new { area = "Admin" }),
                "Teacher" => RedirectToAction("Index", "Dashboard", new { area = "Teacher" }),
                _ => RedirectToAction("Index", "Dashboard", new { area = "Student" })
            };
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            ViewBag.Guruhlar = await _context.Guruhlar
                .Include(g => g.Yonalish)
                .ToListAsync();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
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

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Rol);
                TempData["Muvaffaqiyat"] = "Ro'yxatdan muvaffaqiyatli o'tdingiz! Endi tizimga kirishingiz mumkin.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            ViewBag.Guruhlar = await _context.Guruhlar.Include(g => g.Yonalish).ToListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var log = new AuditLog
                    {
                        FoydalanuvchiId = user.Id,
                        Harakat = "Tizimdan chiqdi",
                        IpManzil = HttpContext.Connection.RemoteIpAddress?.ToString()
                    };
                    _context.AuditLoglari.Add(log);
                    await _context.SaveChangesAsync();
                }
            }
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        // Face ID verification endpoint
        [HttpPost]
        public IActionResult FaceIdVerify([FromBody] FaceIdRequest request)
        {
            // In production this would use face recognition API
            // Here we simulate a verification
            var result = new { success = true, message = "Yuz muvaffaqiyatli aniqlandi" };
            return Json(result);
        }
    }

    public class FaceIdRequest
    {
        public string? ImageData { get; set; }
        public string? UserId { get; set; }
    }
}
