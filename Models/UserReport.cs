namespace TheNewsToday.Models
{
    public class UserReport
    {
        public int Id { get; set; }
        public string ReporterId { get; set; } = string.Empty; 
        public string ReportedUserId { get; set; } = string.Empty; 
        public string Reason { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; } = DateTime.Now;
        public bool IsResolved { get; set; } = false;
    }
}
