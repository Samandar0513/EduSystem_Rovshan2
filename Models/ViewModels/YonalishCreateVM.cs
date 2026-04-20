using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class YonalishCreateVM
    {
        [Required] public string Nomi { get; set; } = "";
        public string? Kodi { get; set; }
        [Required] public int FakultetId { get; set; }
        public string? Tavsif { get; set; }
    }
}