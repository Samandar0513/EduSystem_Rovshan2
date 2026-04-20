using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ism kiritilishi shart")]
        public string Ism { get; set; } = "";

        [Required(ErrorMessage = "Familiya kiritilishi shart")]
        public string Familiya { get; set; } = "";

        [Required(ErrorMessage = "Login kiritilishi shart")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Email kiritilishi shart")]
        [EmailAddress(ErrorMessage = "Email formati noto'g'ri")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Parol kiritilishi shart")]
        [MinLength(6, ErrorMessage = "Parol kamida 6 ta belgi bo'lishi kerak")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Parolni tasdiqlash shart")]
        [Compare("Password", ErrorMessage = "Parollar mos kelmadi")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = "";

        public string Rol { get; set; } = "Student";

        public int? GuruhId { get; set; }

        public string? TelegramId { get; set; }
    }
}