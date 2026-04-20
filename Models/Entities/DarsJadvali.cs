using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class DarsJadvali
    {
        public int Id { get; set; }

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public int GuruhId { get; set; }

        [ForeignKey("GuruhId")]
        public Guruh Guruh { get; set; } = null!;

        public string Kun { get; set; } = "Dushanba";

        public TimeSpan BoshlanishVaqti { get; set; }

        public TimeSpan TugashVaqti { get; set; }

        public string? Xona { get; set; }

        public string Turi { get; set; } = "Offline";
    }
}