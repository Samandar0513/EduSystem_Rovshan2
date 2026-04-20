using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Topshiriq
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Sarlavha { get; set; } = "";

        public string? Tavsif { get; set; }

        public DateTime Deadline { get; set; }

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public string? OqituvchiId { get; set; }

        [ForeignKey("OqituvchiId")]
        public ApplicationUser? Oqituvchi { get; set; }

        public int MaxBall { get; set; } = 100;

        public List<TopshiriqJavob> Javoblar { get; set; } = new();

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}