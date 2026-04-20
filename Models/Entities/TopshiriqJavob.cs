using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class TopshiriqJavob
    {
        public int Id { get; set; }

        public int TopshiriqId { get; set; }

        [ForeignKey("TopshiriqId")]
        public Topshiriq Topshiriq { get; set; } = null!;

        public string? TalabaId { get; set; }

        [ForeignKey("TalabaId")]
        public ApplicationUser? Talaba { get; set; }

        public string? FaylUrl { get; set; }

        public string? Izoh { get; set; }

        public int? Ball { get; set; }

        public string? OqituvchiFikri { get; set; }

        public double PlagiatFoizi { get; set; } = 0;

        public DateTime YuborilganVaqt { get; set; } = DateTime.Now;

        public bool Tekshirilgan { get; set; } = false;
    }
}