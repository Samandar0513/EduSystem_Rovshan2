using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string Ism { get; set; } = "";

        [Required, MaxLength(100)]
        public string Familiya { get; set; } = "";

        public string? FaceIdData { get; set; }
        public string? RasmUrl { get; set; }

        public int? GuruhId { get; set; }

        [ForeignKey("GuruhId")]
        public Guruh? Guruh { get; set; }

        public bool IsBlocked { get; set; } = false;

        public string Rol { get; set; } = "Student";

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        public string? TelegramId { get; set; }

        public string FullName => $"{Ism} {Familiya}";
    }
}