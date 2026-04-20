using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSystem.Models.Entities
{
    public class TestSavol
    {
        public int Id { get; set; }

        [Required]
        public string Savol { get; set; } = "";

        public int TestId { get; set; }

        [ForeignKey("TestId")]
        public Test Test { get; set; } = null!;

        public List<TestJavob> Javoblar { get; set; } = new();

        public int Ball { get; set; } = 1;
    }
}