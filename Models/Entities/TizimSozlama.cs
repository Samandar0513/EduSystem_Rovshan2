namespace EduSystem.Models.Entities
{
    public class TizimSozlama
    {
        public int Id { get; set; }

        public string Kalit { get; set; } = "";

        public string? Qiymat { get; set; }

        public string? Izoh { get; set; }

        public DateTime OzgartirilganVaqt { get; set; } = DateTime.Now;
    }
}