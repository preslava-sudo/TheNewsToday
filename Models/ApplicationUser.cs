using Microsoft.AspNetCore.Identity;

namespace TheNewsToday.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Bio { get; set; }
        public string? DisplayName { get; set; }
        public string? ProfilePicturePath { get; set; }
        public DateTime MemberSince { get; set; } = DateTime.Now;
    }
}

