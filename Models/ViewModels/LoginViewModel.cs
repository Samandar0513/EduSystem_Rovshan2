using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Login kiritilishi shart")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Parol kiritilishi shart")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}