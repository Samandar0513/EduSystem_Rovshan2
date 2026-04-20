using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string? FoydalanuvchiId { get; set; }

        [ForeignKey("FoydalanuvchiId")]
        public ApplicationUser? Foydalanuvchi { get; set; }

        public string Harakat { get; set; } = "";

        public string? Jadval { get; set; }

        public string? EskiQiymat { get; set; }

        public string? YangiQiymat { get; set; }

        public string? IpManzil { get; set; }

        public DateTime Vaqt { get; set; } = DateTime.Now;
    }
}