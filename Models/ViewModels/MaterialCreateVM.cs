using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class MaterialCreateVM
    {
        [Required] public string Sarlavha { get; set; } = "";
        public string Turi { get; set; } = "PDF";
        public string? VideoUrl { get; set; }
        public string? Mazmun { get; set; }
        [Required] public int FanId { get; set; }
        public IFormFile? Fayl { get; set; }
    }
}