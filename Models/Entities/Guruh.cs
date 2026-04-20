using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class Guruh
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Nomi { get; set; } = "";

        public int YonalishId { get; set; }

        [ForeignKey("YonalishId")]
        public Yonalish Yonalish { get; set; } = null!;

        public int Kurs { get; set; } = 1;
        public int Semestr { get; set; } = 1;

        public List<ApplicationUser> Talabalar { get; set; } = new();
    }
}