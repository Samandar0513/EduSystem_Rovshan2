using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class AloqaVM
    {
        [Required(ErrorMessage = "Ismingizni kiriting")]
        public string Ism { get; set; } = "";

        [Required(ErrorMessage = "Email kiriting")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Xabar kiriting")]
        public string Xabar { get; set; } = "";
    }
}