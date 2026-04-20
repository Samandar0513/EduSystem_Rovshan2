using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class TopshiriqJavobVM
    {
        [Required] public int TopshiriqId { get; set; }
        public string? Izoh { get; set; }
        public IFormFile? Fayl { get; set; }
    }
}