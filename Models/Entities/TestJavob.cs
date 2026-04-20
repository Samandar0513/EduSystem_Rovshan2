using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class TestJavob
    {
        public int Id { get; set; }

        [Required]
        public string Javob { get; set; } = "";

        public bool TogriBi { get; set; } = false;

        public int SavolId { get; set; }

        [ForeignKey("SavolId")]
        public TestSavol Savol { get; set; } = null!;
    }
}