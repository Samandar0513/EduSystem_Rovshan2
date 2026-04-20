using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class DarsJadvaliCreateVM
    {
        [Required] public int FanId { get; set; }
        [Required] public int GuruhId { get; set; }
        [Required] public string Kun { get; set; } = "Dushanba";
        [Required] public TimeSpan BoshlanishVaqti { get; set; }
        [Required] public TimeSpan TugashVaqti { get; set; }
        public string? Xona { get; set; }
        public string Turi { get; set; } = "Offline";
    }
}