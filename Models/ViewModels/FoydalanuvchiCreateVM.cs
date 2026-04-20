using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class FoydalanuvchiCreateVM
    {
        [Required] public string Ism { get; set; } = "";
        [Required] public string Familiya { get; set; } = "";
        [Required] public string UserName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        [Required] public string Rol { get; set; } = "Student";
        public int? GuruhId { get; set; }
        public string? TelegramId { get; set; }
        public IFormFile? Rasm { get; set; }
    }
}