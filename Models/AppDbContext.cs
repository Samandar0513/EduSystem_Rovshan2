using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EduSystem.Models.Entities;

namespace EduSystem.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Fakultet> Fakultetlar { get; set; }
        public DbSet<Yonalish> Yonalishlar { get; set; }
        public DbSet<Guruh> Guruhlar { get; set; }
        public DbSet<Fan> Fanlar { get; set; }
        public DbSet<DarsMateriali> DarsMateriallari { get; set; }
        public DbSet<Topshiriq> Topshiriqlar { get; set; }
        public DbSet<TopshiriqJavob> TopshiriqJavoblari { get; set; }
        public DbSet<Test> Testlar { get; set; }
        public DbSet<TestSavol> TestSavollar { get; set; }
        public DbSet<TestJavob> TestJavoblar { get; set; }
        public DbSet<TestNatija> TestNatijalari { get; set; }
        public DbSet<Davomat> Davomatlar { get; set; }
        public DbSet<Baho> Baholar { get; set; }
        public DbSet<Elon> Elonlar { get; set; }
        public DbSet<AloqaXabar> AloqaXabarlari { get; set; }
        public DbSet<ChatXabar> ChatXabarlari { get; set; }
        public DbSet<FaceIdLog> FaceIdLoglari { get; set; }
        public DbSet<AuditLog> AuditLoglari { get; set; }
        public DbSet<Yangilik> Yangiliklar { get; set; }
        public DbSet<LaboratoriyaIshi> LaboratoriyaIshlari { get; set; }
        public DbSet<LaboratoriyaJavob> LaboratoriyaJavoblari { get; set; }
        public DbSet<DarsJadvali> DarsJadvallari { get; set; }
        public DbSet<OnlineDars> OnlineDarslar { get; set; }
        public DbSet<TizimSozlama> TizimSozlamalari { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Fan - OqituvchiUser
            builder.Entity<Fan>()
                .HasOne(f => f.OqituvchiUser)
                .WithMany()
                .HasForeignKey(f => f.OqituvchiId)
                .OnDelete(DeleteBehavior.SetNull);

            // Guruh - Yonalish
            builder.Entity<Guruh>()
                .HasOne(g => g.Yonalish)
                .WithMany(y => y.Guruhlar)
                .HasForeignKey(g => g.YonalishId)
                .OnDelete(DeleteBehavior.Restrict);

            // Davomat - Talaba
            builder.Entity<Davomat>()
                .HasOne(d => d.Talaba)
                .WithMany()
                .HasForeignKey(d => d.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Baho - Talaba
            builder.Entity<Baho>()
                .HasOne(b => b.Talaba)
                .WithMany()
                .HasForeignKey(b => b.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Baho - Fan
            builder.Entity<Baho>()
                .HasOne(b => b.Fan)
                .WithMany()
                .HasForeignKey(b => b.FanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Davomat - Fan
            builder.Entity<Davomat>()
                .HasOne(d => d.Fan)
                .WithMany()
                .HasForeignKey(d => d.FanId)
                .OnDelete(DeleteBehavior.Restrict);

            // TopshiriqJavob - Talaba
            builder.Entity<TopshiriqJavob>()
                .HasOne(j => j.Talaba)
                .WithMany()
                .HasForeignKey(j => j.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // TestNatija - Talaba
            builder.Entity<TestNatija>()
                .HasOne(n => n.Talaba)
                .WithMany()
                .HasForeignKey(n => n.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // ChatXabar - Jonatuvchi
            builder.Entity<ChatXabar>()
                .HasOne(c => c.Jonatuvchi)
                .WithMany()
                .HasForeignKey(c => c.JonatuvchiId)
                .OnDelete(DeleteBehavior.Restrict);

            // ChatXabar - Qabulluvchi
            builder.Entity<ChatXabar>()
                .HasOne(c => c.Qabulluvchi)
                .WithMany()
                .HasForeignKey(c => c.QabulluvchiId)
                .OnDelete(DeleteBehavior.Restrict);

            // FaceIdLog - Talaba
            builder.Entity<FaceIdLog>()
                .HasOne(f => f.Talaba)
                .WithMany()
                .HasForeignKey(f => f.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Elon - Mualllif
            builder.Entity<Elon>()
                .HasOne(e => e.Mualllif)
                .WithMany()
                .HasForeignKey(e => e.MualllifId)
                .OnDelete(DeleteBehavior.Restrict);

            // LaboratoriyaJavob - Talaba
            builder.Entity<LaboratoriyaJavob>()
                .HasOne(l => l.Talaba)
                .WithMany()
                .HasForeignKey(l => l.TalabaId)
                .OnDelete(DeleteBehavior.Restrict);

            // OnlineDars - Oqituvchi
            builder.Entity<OnlineDars>()
                .HasOne(o => o.Oqituvchi)
                .WithMany()
                .HasForeignKey(o => o.OqituvchiId)
                .OnDelete(DeleteBehavior.Restrict);

            // LaboratoriyaIshi - Oqituvchi
            builder.Entity<LaboratoriyaIshi>()
                .HasOne(l => l.Oqituvchi)
                .WithMany()
                .HasForeignKey(l => l.OqituvchiId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
