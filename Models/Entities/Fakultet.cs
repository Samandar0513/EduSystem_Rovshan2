using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.Entities
{
    public class Fakultet
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Nomi { get; set; } = "";

        public string? Dekani { get; set; }
        public string? Tavsif { get; set; }
        public string? RasmUrl { get; set; }

        public List<Yonalish> Yonalishlar { get; set; } = new();

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;
    }
}