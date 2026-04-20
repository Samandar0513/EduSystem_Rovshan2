using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class FaceIdLog
    {
        public int Id { get; set; }

        public string TalabaId { get; set; } = "";

        [ForeignKey("TalabaId")]
        public ApplicationUser Talaba { get; set; } = null!;

        public int? TestId { get; set; }

        [ForeignKey("TestId")]
        public Test? Test { get; set; }

        public bool MosKeldi { get; set; }

        public string? Sabab { get; set; }

        public string? IpManzil { get; set; }

        public string? Qurilma { get; set; }

        public DateTime Vaqt { get; set; } = DateTime.Now;
    }
}