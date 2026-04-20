using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class SavolCreateVM
    {
        [Required] public string Savol { get; set; } = "";
        [Required] public int TestId { get; set; }
        public int Ball { get; set; } = 1;
        public List<JavobVM> Javoblar { get; set; } = new();
    }
}