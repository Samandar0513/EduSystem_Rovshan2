using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.Entities
{
    public class AloqaXabar
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ism { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Xabar { get; set; } = "";

        public bool OqilganMi { get; set; } = false;

        public bool SpamMi { get; set; } = false;

        public DateTime YuborilganVaqt { get; set; } = DateTime.Now;
    }
}