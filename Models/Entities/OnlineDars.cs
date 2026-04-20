using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class OnlineDars
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Sarlavha { get; set; } = "";

        public int FanId { get; set; }

        [ForeignKey("FanId")]
        public Fan Fan { get; set; } = null!;

        public string? ZoomYakiMeetLink { get; set; }

        public string? YozuvUrl { get; set; }

        public DateTime BoshlanishVaqti { get; set; }

        public DateTime? TugashVaqti { get; set; }

        public bool FaolMi { get; set; } = false;

        public string OqituvchiId { get; set; } = "";

        [ForeignKey("OqituvchiId")]
        public ApplicationUser Oqituvchi { get; set; } = null!;
    }
}