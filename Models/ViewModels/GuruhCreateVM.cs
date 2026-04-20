using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class GuruhCreateVM
    {
        [Required] public string Nomi { get; set; } = "";
        [Required] public int YonalishId { get; set; }
        [Range(1, 6)] public int Kurs { get; set; } = 1;
        [Range(1, 12)] public int Semestr { get; set; } = 1;
    }
}