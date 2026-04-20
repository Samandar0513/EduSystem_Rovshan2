using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models;
using EduSystem.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Papkalarni yaratish
if (!Directory.Exists(Path.Combine(builder.Environment.WebRootPath, "uploads")))
{
    Directory.CreateDirectory(Path.Combine(builder.Environment.WebRootPath, "uploads"));
    var uploadFolders = new[] { "materials", "topshiriqlar", "lab" };
    foreach (var folder in uploadFolders)
    {
        Directory.CreateDirectory(Path.Combine(builder.Environment.WebRootPath, "uploads", folder));
    }
}

if (!Directory.Exists(Path.Combine(builder.Environment.WebRootPath, "img")))
{
    Directory.CreateDirectory(Path.Combine(builder.Environment.WebRootPath, "img"));
    var imgFolders = new[] { "fanlar", "users", "elonlar", "yangilik", "fakultet", "courses" };
    foreach (var folder in imgFolders)
    {
        Directory.CreateDirectory(Path.Combine(builder.Environment.WebRootPath, "img", folder));
    }
}

builder.Services.AddControllersWithViews();

// SQL Server LocalDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = false;
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        context.Database.EnsureCreated();

        // 1. Rollar
        string[] roles = { "Admin", "Teacher", "Student" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Admin
        if (await userManager.FindByNameAsync("admin") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@edusystem.uz",
                Ism = "Administrator",
                Familiya = "Tizim",
                Rol = "Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // 3. O'qituvchilar
        var teachers = new Dictionary<string, ApplicationUser>();

        if (await userManager.FindByNameAsync("teacher1") == null)
        {
            var teacher = new ApplicationUser
            {
                UserName = "teacher1",
                Email = "teacher1@edusystem.uz",
                Ism = "Alisher",
                Familiya = "Karimov",
                Rol = "Teacher",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(teacher, "Teacher@123");
            await userManager.AddToRoleAsync(teacher, "Teacher");
            teachers["teacher1"] = teacher;
        }
        else
        {
            teachers["teacher1"] = await userManager.FindByNameAsync("teacher1");
        }

        if (await userManager.FindByNameAsync("teacher2") == null)
        {
            var teacher2 = new ApplicationUser
            {
                UserName = "teacher2",
                Email = "teacher2@edusystem.uz",
                Ism = "Gulnora",
                Familiya = "Rahimova",
                Rol = "Teacher",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(teacher2, "Teacher@123");
            await userManager.AddToRoleAsync(teacher2, "Teacher");
            teachers["teacher2"] = teacher2;
        }

        if (await userManager.FindByNameAsync("teacher3") == null)
        {
            var teacher3 = new ApplicationUser
            {
                UserName = "teacher3",
                Email = "teacher3@edusystem.uz",
                Ism = "Jasur",
                Familiya = "Toshmatov",
                Rol = "Teacher",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(teacher3, "Teacher@123");
            await userManager.AddToRoleAsync(teacher3, "Teacher");
            teachers["teacher3"] = teacher3;
        }

        // 4. Fakultetlar
        if (!context.Fakultetlar.Any())
        {
            var f1 = new Fakultet { Nomi = "Axborot texnologiyalari fakulteti", Dekani = "Prof. Rashidov A.R.", Tavsif = "Zamonaviy IT ta'lim markazi", RasmUrl = "/img/fakultet/it.jpg" };
            var f2 = new Fakultet { Nomi = "Iqtisodiyot va boshqaruv fakulteti", Dekani = "Prof. Yusupova N.S.", Tavsif = "Iqtisodiy va menejment fanlar markazi", RasmUrl = "/img/fakultet/iqtisod.jpg" };
            var f3 = new Fakultet { Nomi = "Muhandislik fakulteti", Dekani = "Prof. Turgunov B.K.", Tavsif = "Muhandislik va texnologiya yo'nalishlari", RasmUrl = "/img/fakultet/muhandislik.jpg" };
            context.Fakultetlar.AddRange(f1, f2, f3);
            await context.SaveChangesAsync();

            // 5. Yo'nalishlar
            var y1 = new Yonalish { Nomi = "Dasturiy injiniring", Kodi = "DI", FakultetId = f1.Id, Tavsif = "Dasturiy ta'minot ishlab chiqarish" };
            var y2 = new Yonalish { Nomi = "Axborot xavfsizligi", Kodi = "AX", FakultetId = f1.Id, Tavsif = "Axborot tizimlarini himoya qilish" };
            var y3 = new Yonalish { Nomi = "Sun'iy intellekt", Kodi = "SI", FakultetId = f1.Id, Tavsif = "AI va mashina o'rganish" };
            var y4 = new Yonalish { Nomi = "Buxgalteriya hisobi", Kodi = "BH", FakultetId = f2.Id, Tavsif = "Buxgalteriya va audit" };
            var y5 = new Yonalish { Nomi = "Marketing", Kodi = "MK", FakultetId = f2.Id, Tavsif = "Raqamli marketing" };
            context.Yonalishlar.AddRange(y1, y2, y3, y4, y5);
            await context.SaveChangesAsync();

            // 6. Guruhlar
            var g1 = new Guruh { Nomi = "DI-101", YonalishId = y1.Id, Kurs = 1, Semestr = 1 };
            var g2 = new Guruh { Nomi = "DI-102", YonalishId = y1.Id, Kurs = 1, Semestr = 1 };
            var g3 = new Guruh { Nomi = "DI-201", YonalishId = y1.Id, Kurs = 2, Semestr = 3 };
            var g4 = new Guruh { Nomi = "AX-101", YonalishId = y2.Id, Kurs = 1, Semestr = 1 };
            var g5 = new Guruh { Nomi = "SI-101", YonalishId = y3.Id, Kurs = 1, Semestr = 1 };
            context.Guruhlar.AddRange(g1, g2, g3, g4, g5);
            await context.SaveChangesAsync();
        }

        // 7. Talabalar
        var guruh101 = await context.Guruhlar.FirstOrDefaultAsync(g => g.Nomi == "DI-101");

        if (await userManager.FindByNameAsync("student1") == null && guruh101 != null)
        {
            var student1 = new ApplicationUser
            {
                UserName = "student1",
                Email = "student1@edusystem.uz",
                Ism = "Bobur",
                Familiya = "Aliyev",
                GuruhId = guruh101.Id,
                Rol = "Student",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(student1, "Student@123");
            await userManager.AddToRoleAsync(student1, "Student");
        }

        if (await userManager.FindByNameAsync("student2") == null && guruh101 != null)
        {
            var student2 = new ApplicationUser
            {
                UserName = "student2",
                Email = "student2@edusystem.uz",
                Ism = "Madina",
                Familiya = "Ismailova",
                GuruhId = guruh101.Id,
                Rol = "Student",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(student2, "Student@123");
            await userManager.AddToRoleAsync(student2, "Student");
        }

        // 8. Fanlar
        if (!context.Fanlar.Any() && guruh101 != null)
        {
            var oqituvchi1 = teachers["teacher1"];
            var oqituvchi2 = teachers["teacher2"];
            var oqituvchi3 = teachers["teacher3"];

            var fanlar = new List<Fan>
            {
                new Fan { Nomi = "Dasturlash asoslari", Kodi = "CS101", Kredit = 4, Semestr = 1, Turi = "Nazariy", OqituvchiId = oqituvchi1?.Id, GuruhId = guruh101.Id, Tavsif = "C# va .NET asoslari" },
                new Fan { Nomi = "Ma'lumotlar bazasi", Kodi = "CS102", Kredit = 4, Semestr = 1, Turi = "Nazariy", OqituvchiId = oqituvchi1?.Id, GuruhId = guruh101.Id, Tavsif = "SQL va ma'lumotlar bazasi" },
                new Fan { Nomi = "Matematika", Kodi = "MATH101", Kredit = 3, Semestr = 1, Turi = "Nazariy", OqituvchiId = oqituvchi2?.Id, GuruhId = guruh101.Id, Tavsif = "Oliy matematika" },
                new Fan { Nomi = "Ingliz tili", Kodi = "ENG101", Kredit = 2, Semestr = 1, Turi = "Amaliy", OqituvchiId = oqituvchi3?.Id, GuruhId = guruh101.Id, Tavsif = "Texnik ingliz tili" },
                new Fan { Nomi = "Web dasturlash", Kodi = "CS203", Kredit = 5, Semestr = 3, Turi = "Amaliy", OqituvchiId = oqituvchi1?.Id, GuruhId = guruh101.Id, Tavsif = "HTML, CSS, JavaScript, React" }
            };
            context.Fanlar.AddRange(fanlar);
            await context.SaveChangesAsync();
        }

        // 9. Dars jadvallari
        if (!context.DarsJadvallari.Any() && guruh101 != null)
        {
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");
            var malumotlar = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Ma'lumotlar bazasi");
            var matematika = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Matematika");
            var ingliz = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Ingliz tili");

            var jadvallar = new List<DarsJadvali>
            {
                new DarsJadvali { FanId = dasturlash?.Id ?? 1, GuruhId = guruh101.Id, Kun = "Dushanba", BoshlanishVaqti = new TimeSpan(9, 0, 0), TugashVaqti = new TimeSpan(10, 30, 0), Xona = "101", Turi = "Offline" },
                new DarsJadvali { FanId = malumotlar?.Id ?? 2, GuruhId = guruh101.Id, Kun = "Seshanba", BoshlanishVaqti = new TimeSpan(11, 0, 0), TugashVaqti = new TimeSpan(12, 30, 0), Xona = "102", Turi = "Offline" },
                new DarsJadvali { FanId = matematika?.Id ?? 3, GuruhId = guruh101.Id, Kun = "Chorshanba", BoshlanishVaqti = new TimeSpan(9, 0, 0), TugashVaqti = new TimeSpan(10, 30, 0), Xona = "201", Turi = "Offline" },
                new DarsJadvali { FanId = ingliz?.Id ?? 4, GuruhId = guruh101.Id, Kun = "Payshanba", BoshlanishVaqti = new TimeSpan(14, 0, 0), TugashVaqti = new TimeSpan(15, 30, 0), Xona = "301", Turi = "Online" }
            };
            context.DarsJadvallari.AddRange(jadvallar);
            await context.SaveChangesAsync();
        }

        // 10. Dars materiallari
        if (!context.DarsMateriallari.Any())
        {
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");
            var yuklagan = teachers["teacher1"];

            var materiallar = new List<DarsMateriali>
            {
                new DarsMateriali { Sarlavha = "C# asoslari - 1-dars", Turi = "PDF", Mazmun = "C# tilining asosiy tushunchalari", FanId = dasturlash?.Id ?? 1, YuklaganId = yuklagan?.Id },
                new DarsMateriali { Sarlavha = "OOP tushunchalari", Turi = "Video", VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ", FanId = dasturlash?.Id ?? 1, YuklaganId = yuklagan?.Id },
                new DarsMateriali { Sarlavha = "SQL asoslari", Turi = "PDF", Mazmun = "SELECT, INSERT, UPDATE, DELETE", FanId = dasturlash?.Id ?? 1, YuklaganId = yuklagan?.Id }
            };
            context.DarsMateriallari.AddRange(materiallar);
            await context.SaveChangesAsync();
        }

        // 11. Topshiriqlar
        if (!context.Topshiriqlar.Any())
        {
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");
            var oqituvchi = teachers["teacher1"];

            var topshiriqlar = new List<Topshiriq>
            {
                new Topshiriq { Sarlavha = "1-amaliy ish", Tavsif = "C# da kalkulyator yozish", Deadline = DateTime.Now.AddDays(7), FanId = dasturlash?.Id ?? 1, OqituvchiId = oqituvchi?.Id, MaxBall = 100 },
                new Topshiriq { Sarlavha = "2-amaliy ish", Tavsif = "To-do list dasturi", Deadline = DateTime.Now.AddDays(14), FanId = dasturlash?.Id ?? 1, OqituvchiId = oqituvchi?.Id, MaxBall = 100 }
            };
            context.Topshiriqlar.AddRange(topshiriqlar);
            await context.SaveChangesAsync();
        }

        // 12. E'lonlar
        if (!context.Elonlar.Any())
        {
            var admin = await userManager.FindByNameAsync("admin");
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");

            var elonlar = new List<Elon>
            {
                new Elon { Sarlavha = "Yangi o'quv yili boshlanishi", Mazmun = "2024-2025 o'quv yili 1-sentabrdan boshlanadi", MualllifId = admin?.Id ?? "", FanId = null },
                new Elon { Sarlavha = "Dars jadvali o'zgartirildi", Mazmun = "Iltimos, yangi jadval bilan tanishib chiqing", MualllifId = admin?.Id ?? "", FanId = dasturlash?.Id },
                new Elon { Sarlavha = "Midterm imtihonlari", Mazmun = "Midterm imtihonlari 15-noyabrdan boshlanadi", MualllifId = admin?.Id ?? "", FanId = null }
            };
            context.Elonlar.AddRange(elonlar);
            await context.SaveChangesAsync();
        }

        // 13. Yangiliklar
        if (!context.Yangiliklar.Any())
        {
            var yangiliklar = new List<Yangilik>
            {
                new Yangilik { Sarlavha = "Masofaviy ta'lim tizimi ishga tushirildi", Mazmun = "Universitetimizning yangi masofaviy ta'lim tizimi muvaffaqiyatli ishga tushirildi. Endilikda barcha fanlarni onlayn o'rganish imkoniyati mavjud.", Turi = "TizimYangilanish", RasmUrl = "/img/courses/online.jpg", FaolMi = true },
                new Yangilik { Sarlavha = "2024-2025 o'quv yili boshlanishi", Mazmun = "Yangi o'quv yili boshlanishi munosabati bilan barcha talabalar va o'qituvchilarga tabriklar! 1-sentabr kuni tantanali majlis bo'lib o'tadi.", Turi = "Elon", RasmUrl = "/img/courses/graduation.jpg", FaolMi = true },
                new Yangilik { Sarlavha = "Face ID tizimi yangilandi", Mazmun = "Test topshirish vaqtida yuz tanish tizimi yangilangan versiyaga o'tkazildi. Endilikda talabalar yuzlari orqali identifikatsiyadan o'tadi.", Turi = "TizimYangilanish", RasmUrl = "/img/courses/faceid.jpg", FaolMi = true }
            };
            context.Yangiliklar.AddRange(yangiliklar);
            await context.SaveChangesAsync();
        }

        // 14. Tizim sozlamalari
        if (!context.TizimSozlamalari.Any())
        {
            var sozlamalar = new List<TizimSozlama>
            {
                new TizimSozlama { Kalit = "SiteName", Qiymat = "EduSystem", Izoh = "Sayt nomi" },
                new TizimSozlama { Kalit = "DefaultPassword", Qiymat = "Student@123", Izoh = "Yangi talabalar uchun default parol" },
                new TizimSozlama { Kalit = "FaceIdEnabled", Qiymat = "true", Izoh = "Face ID tizimi faol" },
                new TizimSozlama { Kalit = "MaintenanceMode", Qiymat = "false", Izoh = "Texnik ishlar rejimi" }
            };
            context.TizimSozlamalari.AddRange(sozlamalar);
            await context.SaveChangesAsync();
        }

        // 15. Davomat
        if (!context.Davomatlar.Any())
        {
            var student1 = await userManager.FindByNameAsync("student1");
            var student2 = await userManager.FindByNameAsync("student2");
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");

            if (student1 != null && student2 != null && dasturlash != null)
            {
                var davomatlar = new List<Davomat>();
                for (int i = 0; i < 7; i++)
                {
                    var sana = DateTime.Today.AddDays(-i);
                    davomatlar.Add(new Davomat { TalabaId = student1.Id, FanId = dasturlash.Id, Sana = sana, Keldi = true, KechQoldi = false });
                    davomatlar.Add(new Davomat { TalabaId = student2.Id, FanId = dasturlash.Id, Sana = sana, Keldi = i % 2 == 0, KechQoldi = i == 3 });
                }
                context.Davomatlar.AddRange(davomatlar);
                await context.SaveChangesAsync();
            }
        }

        // 16. Baholar
        if (!context.Baholar.Any())
        {
            var student1 = await userManager.FindByNameAsync("student1");
            var student2 = await userManager.FindByNameAsync("student2");
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");
            var malumotlar = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Ma'lumotlar bazasi");
            var matematika = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Matematika");

            if (student1 != null && student2 != null && dasturlash != null)
            {
                var baholar = new List<Baho>
                {
                    new Baho { TalabaId = student1.Id, FanId = dasturlash.Id, Turi = "Oraliq", Ball = 85, MaxBall = 100, Sana = DateTime.Now.AddDays(-15), Izoh = "Yaxshi" },
                    new Baho { TalabaId = student1.Id, FanId = dasturlash.Id, Turi = "Amaliy", Ball = 90, MaxBall = 100, Sana = DateTime.Now.AddDays(-7), Izoh = "A'lo" },
                    new Baho { TalabaId = student1.Id, FanId = malumotlar?.Id ?? 2, Turi = "Oraliq", Ball = 75, MaxBall = 100, Sana = DateTime.Now.AddDays(-10), Izoh = "Yaxshi" },
                    new Baho { TalabaId = student1.Id, FanId = matematika?.Id ?? 3, Turi = "Oraliq", Ball = 60, MaxBall = 100, Sana = DateTime.Now.AddDays(-5), Izoh = "Qoniqarli" },
                    new Baho { TalabaId = student2.Id, FanId = dasturlash.Id, Turi = "Oraliq", Ball = 95, MaxBall = 100, Sana = DateTime.Now.AddDays(-15), Izoh = "A'lo" },
                    new Baho { TalabaId = student2.Id, FanId = dasturlash.Id, Turi = "Amaliy", Ball = 88, MaxBall = 100, Sana = DateTime.Now.AddDays(-7), Izoh = "Yaxshi" }
                };
                context.Baholar.AddRange(baholar);
                await context.SaveChangesAsync();
            }
        }

        // 17. Aloqa xabarlari (test uchun)
        if (!context.AloqaXabarlari.Any())
        {
            var aloqaXabarlar = new List<AloqaXabar>
            {
                new AloqaXabar { Ism = "Test User", Email = "test@example.com", Xabar = "Tizim juda zo'r!", OqilganMi = true, SpamMi = false },
                new AloqaXabar { Ism = "John Doe", Email = "john@example.com", Xabar = "Yordam kerak", OqilganMi = false, SpamMi = false }
            };
            context.AloqaXabarlari.AddRange(aloqaXabarlar);
            await context.SaveChangesAsync();
        }

        // 18. Online darslar
        if (!context.OnlineDarslar.Any())
        {
            var dasturlash = await context.Fanlar.FirstOrDefaultAsync(f => f.Nomi == "Dasturlash asoslari");
            var oqituvchi = teachers["teacher1"];

            if (dasturlash != null && oqituvchi != null)
            {
                var onlineDarslar = new List<OnlineDars>
                {
                    new OnlineDars { Sarlavha = "C# asoslari", FanId = dasturlash.Id, ZoomYakiMeetLink = "https://zoom.us/j/123456789", BoshlanishVaqti = DateTime.Now.AddDays(1), OqituvchiId = oqituvchi.Id, FaolMi = true },
                    new OnlineDars { Sarlavha = "OOP tushunchalari", FanId = dasturlash.Id, ZoomYakiMeetLink = "https://zoom.us/j/987654321", BoshlanishVaqti = DateTime.Now.AddDays(3), OqituvchiId = oqituvchi.Id, FaolMi = false }
                };
                context.OnlineDarslar.AddRange(onlineDarslar);
                await context.SaveChangesAsync();
            }
        }

        Console.WriteLine("Seeding muvaffaqiyatli yakunlandi!");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Seeding xatosi: {Message}", ex.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();