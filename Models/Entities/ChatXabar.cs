using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class ChatXabar
    {
        public int Id { get; set; }

        public string JonatuvchiId { get; set; } = "";

        [ForeignKey("JonatuvchiId")]
        public ApplicationUser Jonatuvchi { get; set; } = null!;

        public string QabulluvchiId { get; set; } = "";

        [ForeignKey("QabulluvchiId")]
        public ApplicationUser Qabulluvchi { get; set; } = null!;

        public string Matn { get; set; } = "";

        public string? FaylUrl { get; set; }

        public DateTime Vaqt { get; set; } = DateTime.Now;

        public bool OqilganMi { get; set; } = false;

        public int? FanId { get; set; }

        public bool GuruhChatMi { get; set; } = false;
    }
}