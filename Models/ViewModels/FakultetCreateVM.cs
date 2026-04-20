using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class FakultetCreateVM
    {
        [Required] public string Nomi { get; set; } = "";
        public string? Dekani { get; set; }
        public string? Tavsif { get; set; }
        public IFormFile? Rasm { get; set; }
    }
}