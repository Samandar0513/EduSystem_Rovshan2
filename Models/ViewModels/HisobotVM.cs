namespace EduSystem.Models.ViewModels
{
    public class HisobotVM
    {
        public int? FanId { get; set; }
        public int? GuruhId { get; set; }
        public DateTime? BoshlanishSana { get; set; }
        public DateTime? TugashSana { get; set; }
        public string Turi { get; set; } = "Baholar"; // Baholar, Davomat, Faollik
    }
}