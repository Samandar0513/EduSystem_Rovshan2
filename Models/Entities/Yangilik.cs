using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.Entities
{
    public class Yangilik
    {
        public int Id { get; set; }

        [Required, MaxLength(300)]
        public string Sarlavha { get; set; } = "";

        public string? Mazmun { get; set; }

        public string? RasmUrl { get; set; }

        public string Turi { get; set; } = "Elon";

        public DateTime YaratilganVaqt { get; set; } = DateTime.Now;

        public bool FaolMi { get; set; } = true;
    }
}