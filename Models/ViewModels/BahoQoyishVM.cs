using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class BahoQoyishVM
    {
        public string TalabaId { get; set; } = "";

        public int FanId { get; set; }

        [Range(0, 100)]
        public int Ball { get; set; }

        public string Turi { get; set; } = "Oraliq";

        public string? Izoh { get; set; }
    }
}