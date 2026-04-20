using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class FoydalanuvchiEditVM
    {
        public string Id { get; set; } = "";
        [Required] public string Ism { get; set; } = "";
        [Required] public string Familiya { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        public string Rol { get; set; } = "Student";
        public int? GuruhId { get; set; }
        public string? TelegramId { get; set; }
        public bool IsBlocked { get; set; }
        public IFormFile? Rasm { get; set; }
        public string? MavjudRasmUrl { get; set; }
    }
}