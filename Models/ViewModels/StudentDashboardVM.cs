namespace EduSystem.Models.ViewModels
{
    public class StudentDashboardVM
    {
        public List<Entities.DarsJadvali> BugundagiDarslar { get; set; } = new();
        public List<Entities.Topshiriq> YaqinDeadlineTopshiriqlar { get; set; } = new();
        public List<Entities.Elon> SoʻnggiElonlar { get; set; } = new();
        public List<Entities.Baho> SoʻnggiNatijalar { get; set; } = new();
        public double UmumiyDavomat { get; set; }
        public List<string> AITavsiyalar { get; set; } = new();
    }
}