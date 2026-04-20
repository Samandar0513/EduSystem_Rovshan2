using EduSystem.Models.Entities;

namespace EduSystem.Models.ViewModels
{
    public class ChatVM
    {
        public string UserId { get; set; } = "";

        public string UserName { get; set; } = "";

        public string FullName { get; set; } = "";

        public List<ChatXabar> Xabarlar { get; set; } = new();
    }
}