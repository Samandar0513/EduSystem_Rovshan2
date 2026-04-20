using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class TestNatija
    {
        public int Id { get; set; }

        public int TestId { get; set; }

        [ForeignKey("TestId")]
        public Test Test { get; set; } = null!;

        public string? TalabaId { get; set; }

        [ForeignKey("TalabaId")]
        public ApplicationUser? Talaba { get; set; }

        public int Ball { get; set; }

        public int MaxBall { get; set; }

        public DateTime BoshlanganVaqt { get; set; }

        public DateTime TugaganVaqt { get; set; }

        public bool FaceIdMosKeldi { get; set; } = true;

        public bool Bloklangan { get; set; } = false;
    }
}