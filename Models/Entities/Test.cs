using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Test
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Nomi { get; set; } = "";

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public int VaqtDaqiqa { get; set; } = 60;

        public int UrinishlarSoni { get; set; } = 1;

        public DateTime BoshlanishVaqti { get; set; }

        public DateTime TugashVaqti { get; set; }

        public bool FaceIdKerak { get; set; } = true;

        public List<TestSavol> Savollar { get; set; } = new();

        public List<TestNatija> Natijalar { get; set; } = new();
    }
}