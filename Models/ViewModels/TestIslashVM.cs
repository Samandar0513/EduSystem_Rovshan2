namespace EduSystem.Models.ViewModels
{
    public class TestIslashVM
    {
        public Entities.Test Test { get; set; } = null!;
        public List<Entities.TestSavol> Savollar { get; set; } = new();
        public Dictionary<int, int> TanlanganJavoblar { get; set; } = new();
    }
}