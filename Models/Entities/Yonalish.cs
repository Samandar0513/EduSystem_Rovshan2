using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Yonalish
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Nomi { get; set; } = "";

        public string? Kodi { get; set; }

        public int FakultetId { get; set; }

        [ForeignKey("FakultetId")]
        public Fakultet Fakultet { get; set; } = null!;

        public List<Guruh> Guruhlar { get; set; } = new();

        public string? Tavsif { get; set; }
    }
}