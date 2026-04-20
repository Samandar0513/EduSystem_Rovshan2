using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class DarsMateriali
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Sarlavha { get; set; } = "";

        public string Turi { get; set; } = "PDF";

        public string? FaylUrl { get; set; }
        public string? VideoUrl { get; set; }
        public string? Mazmun { get; set; }

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public string? YuklaganId { get; set; }

        [ForeignKey("YuklaganId")]
        public ApplicationUser? Yuklagan { get; set; }

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        public int KorishlarSoni { get; set; } = 0;
    }
}