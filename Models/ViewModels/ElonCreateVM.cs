using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class ElonCreateVM
    {
        [Required] public string Sarlavha { get; set; } = "";
        public string? Mazmun { get; set; }
        public int? FanId { get; set; }
        public bool TelegramgaYubor { get; set; } = false;
        public IFormFile? Rasm { get; set; }
    }
}