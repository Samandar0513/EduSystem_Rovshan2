using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Baho
    {
        public int Id { get; set; }

        public string TalabaId { get; set; } = "";

        [ForeignKey("TalabaId")]
        public ApplicationUser Talaba { get; set; } = null!;

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public string Turi { get; set; } = "Oraliq";

        public int Ball { get; set; }

        public int MaxBall { get; set; } = 100;

        public DateTime Sana { get; set; } = DateTime.Now;

        public string? Izoh { get; set; }
    }
}