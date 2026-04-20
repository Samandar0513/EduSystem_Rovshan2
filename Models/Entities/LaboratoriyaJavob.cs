using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class LaboratoriyaJavob
    {
        public int Id { get; set; }

        public int LaboratoriyaIshiId { get; set; }

        [ForeignKey("LaboratoriyaIshiId")]
        public LaboratoriyaIshi LaboratoriyaIshi { get; set; } = null!;

        public string TalabaId { get; set; } = "";

        [ForeignKey("TalabaId")]
        public ApplicationUser Talaba { get; set; } = null!;

        public string? KodMazmuniYaFaylUrl { get; set; }

        public string? Natija { get; set; }

        public int? Ball { get; set; }

        public string? OqituvchiFikri { get; set; }

        public DateTime YuborilganVaqt { get; set; } = DateTime.Now;

        public bool Tekshirilgan { get; set; } = false;
    }
}