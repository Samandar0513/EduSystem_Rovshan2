using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class OnlineDarsCreateVM
    {
        [Required] public string Sarlavha { get; set; } = "";
        [Required] public int FanId { get; set; }
        public string? ZoomYakiMeetLink { get; set; }
        [Required] public DateTime BoshlanishVaqti { get; set; }
    }
}