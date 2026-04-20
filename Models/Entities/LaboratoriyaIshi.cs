using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class LaboratoriyaIshi
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Sarlavha { get; set; } = "";

        public string? Tavsif { get; set; }

        public string? Talablar { get; set; }

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public DateTime Deadline { get; set; }

        public string OqituvchiId { get; set; } = "";

        [ForeignKey("OqituvchiId")]
        public ApplicationUser Oqituvchi { get; set; } = null!;

        public List<LaboratoriyaJavob> Javoblar { get; set; } = new();
    }
}