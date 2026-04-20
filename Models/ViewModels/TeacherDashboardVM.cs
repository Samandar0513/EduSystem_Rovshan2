namespace EduSystem.Models.ViewModels
{
    public class TeacherDashboardVM
    {
        public List<Entities.Fan> OqitayotganFanlar { get; set; } = new();
        public List<Entities.OnlineDars> BugundagiDarslar { get; set; } = new();
        public List<Entities.Topshiriq> KutilayotganTopshiriqlar { get; set; } = new();
        public List<Entities.Elon> SoʻnggiElonlar { get; set; } = new();
        public int JamiTalabalar { get; set; }
    }
}