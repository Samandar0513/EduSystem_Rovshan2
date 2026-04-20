using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Davomat
    {
        public int Id { get; set; }

        public string TalabaId { get; set; } = "";

        [ForeignKey("TalabaId")]
        public ApplicationUser Talaba { get; set; } = null!;

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public DateTime Sana { get; set; } = DateTime.Today;

        public bool Keldi { get; set; } = false;

        public bool KechQoldi { get; set; } = false;

        public bool FaceIdOrqali { get; set; } = false;
    }
}