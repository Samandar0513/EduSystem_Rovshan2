using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class TwoFactorViewModel
    {
        [Required(ErrorMessage = "Kod kiritilishi shart")]
        public string Code { get; set; } = "";

        public string? UserId { get; set; }
    }
}