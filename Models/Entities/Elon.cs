using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Elon
    {
        public int Id { get; set; }

        [Required, MaxLength(300)]
        public string Sarlavha { get; set; } = "";

        public string? Mazmun { get; set; }

        public string MualllifId { get; set; } = "";

        [ForeignKey("MualllifId")]
        public ApplicationUser Mualllif { get; set; } = null!;

        public int? FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan? Fan { get; set; }

        public bool TelegramgaYuborildi { get; set; } = false;

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        public string? RasmUrl { get; set; }
    }
}