using System.ComponentModel.DataAnnotations;

namespace TheNewsToday.Models
{
    public class NewsItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Заглавието е задължително")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Съдържанието е задължително")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моля, изберете категория")]
        public string Category { get; set; } = string.Empty; 

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = true;

        [Required]
        public string Author { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public List<string> LikedByUsers { get; set; } = new List<string>();
        public int Likes { get; set; } 

        public int LikesCount => LikedByUsers?.Count ?? 0;
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}







