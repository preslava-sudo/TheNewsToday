using TheNewsToday.Models;

namespace TheNewsToday.Services
{
    public interface INewsService
    {
        Task<IEnumerable<NewsItem>> GetAllNewsAsync(string? category, string? searchString);
        Task<NewsItem?> GetNewsByIdAsync(int id);
        Task CreateNewsAsync(NewsItem newsItem, IFormFile? imageFile);
        Task UpdateNewsAsync(NewsItem newsItem, IFormFile? imageFile);
        Task DeleteNewsAsync(int id);

        Task<bool> ToggleLikeAsync(int newsId, string userName);

        Task AddCommentAsync(int newsId, string userName, string commentText, int? parentId = null);
        Task<bool> DeleteCommentAsync(int commentId, string currentUser, string adminEmail);
    }
}