using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class LaboratoriyaCreateVM
    {
        [Required] public string Sarlavha { get; set; } = "";
        public string? Tavsif { get; set; }
        public string? Talablar { get; set; }
        [Required] public int FanId { get; set; }
        [Required] public DateTime Deadline { get; set; }
    }
}