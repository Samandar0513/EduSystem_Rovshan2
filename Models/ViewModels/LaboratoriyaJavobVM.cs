namespace EduSystem.Models.ViewModels
{
    public class LaboratoriyaJavobVM
    {
        public int LaboratoriyaIshiId { get; set; }
        public string? KodMazmuniYaFaylUrl { get; set; }
        public IFormFile? Fayl { get; set; }
        public string? Natija { get; set; }
    }
}