using System.ComponentModel.DataAnnotations;

namespace EduSystem.Models.ViewModels
{
    public class TestCreateVM
    {
        [Required] public string Nomi { get; set; } = "";
        [Required] public int FanId { get; set; }
        public int VaqtDaqiqa { get; set; } = 60;
        public int UrinishlarSoni { get; set; } = 1;
        [Required] public DateTime BoshlanishVaqti { get; set; }
        [Required] public DateTime TugashVaqti { get; set; }
        public bool FaceIdKerak { get; set; } = true;
    }
}