namespace EduSystem.Models.ViewModels
{
    public class DavomatVM
    {
        public int FanId { get; set; }
        public DateTime Sana { get; set; } = DateTime.Today;
        public List<TalabaKeldiMi> Talabalar { get; set; } = new();
    }
}