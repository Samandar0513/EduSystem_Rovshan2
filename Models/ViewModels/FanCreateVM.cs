using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class FanCreateVM
    {
        [Required(ErrorMessage = "Fan nomi kiritilishi shart")]
        public string Nomi { get; set; } = "";
        public string? Kodi { get; set; }
        [Range(1, 10)] public int Kredit { get; set; } = 3;
        [Range(1, 12)] public int Semestr { get; set; } = 1;
        public string Turi { get; set; } = "Nazariy";
        public string? OqituvchiId { get; set; }
        public int? GuruhId { get; set; }
        public string? Tavsif { get; set; }
        public IFormFile? Rasm { get; set; }
    }
}