using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace EduSystem.Models.Entities
{
    public class Fan
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Nomi { get; set; } = "";

        public string? Kodi { get; set; }

        public int Kredit { get; set; } = 3;
        public int Semestr { get; set; } = 1;

        public string Turi { get; set; } = "Nazariy";

        public string? OqituvchiId { get; set; }

        [ForeignKey("OqituvchiId")]
        public ApplicationUser? OqituvchiUser { get; set; }

        public string? Tavsif { get; set; }
        public string? RasmUrl { get; set; }

        public int? GuruhId { get; set; }

        [ForeignKey("GuruhId")]
        public Guruh? Guruh { get; set; }

        public List<DarsMateriali> Materiallar { get; set; } = new();
        public List<Topshiriq> Topshiriqlar { get; set; } = new();
        public List<Test> Testlar { get; set; } = new();

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}