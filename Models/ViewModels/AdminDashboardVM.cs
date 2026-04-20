namespace EduSystem.Models.ViewModels
{
    public class AdminDashboardVM
    {
        public int TalabalarSoni { get; set; }

        public int OqituvchilarSoni { get; set; }

        public int FanlarSoni { get; set; }

        public int FaolDarslarSoni { get; set; }

        public int YangiXabarlarSoni { get; set; }

        public int BugundagiTestlar { get; set; }

        public List<ChartData> HaftalikFaollik { get; set; } = new();

        public List<ChartData> FanlarBoyichaQatnashish { get; set; } = new();

        public List<ChartData> FaceIdUrinishlari { get; set; } = new();

        public List<SonggiHarakat> SoʻnggiHarakatlar { get; set; } = new();
    }
}