using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class BaholashVM
    {
        public int JavobId { get; set; }
        [Range(0, 100)] public int Ball { get; set; }
        public string? Fikr { get; set; }
    }
}