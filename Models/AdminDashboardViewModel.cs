using TheNewsToday.Models;

namespace TheNewsToday.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<ApplicationUser> Users { get; set; } = new();
        public int TotalNews { get; set; }
        public int TotalUsers { get; set; }
    }
}
