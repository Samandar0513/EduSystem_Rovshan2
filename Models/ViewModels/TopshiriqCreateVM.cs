using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class TopshiriqCreateVM
    {
        [Required] public string Sarlavha { get; set; } = "";
        public string? Tavsif { get; set; }
        [Required] public DateTime Deadline { get; set; }
        [Required] public int FanId { get; set; }
        public int MaxBall { get; set; } = 100;
        public IFormFile? Fayl { get; set; }
    }
}