using Microsoft.EntityFrameworkCore;
using TheNewsToday.Data;
using TheNewsToday.Models;

namespace TheNewsToday.Services
{
    public class NewsService : INewsService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public NewsService(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<IEnumerable<NewsItem>> GetAllNewsAsync(string? category, string? searchString)
        {
            var query = _context.NewsItems.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(n => n.Title.Contains(searchString) || n.Content.Contains(searchString));

            if (!string.IsNullOrEmpty(category))
                query = query.Where(n => n.Category == category);

            return await query.OrderByDescending(n => n.CreatedAt).ToListAsync();
        }

        public async Task<NewsItem?> GetNewsByIdAsync(int id) =>
            await _context.NewsItems
                .Include(n => n.Comments) // Зареждаме коментарите
                .ThenInclude(c => c.Replies) // Зареждаме и техните отговори
                .FirstOrDefaultAsync(n => n.Id == id);

        public async Task CreateNewsAsync(NewsItem newsItem, IFormFile? imageFile)
        {
            var validCategories = new[] { "От последния час", "В България", "От света", "Бизнес", "Криминална хроника", "Култура", "Спорт" };

            if (string.IsNullOrEmpty(newsItem.Category) || !validCategories.Contains(newsItem.Category))
            {
                newsItem.Category = "Общи";
            }

            newsItem.CreatedAt = DateTime.Now;
            newsItem.Author = "Admin";
            newsItem.LikedByUsers ??= new List<string>();

            // Важно: Инициализираме новата колекция
            newsItem.Comments ??= new List<Comment>();

            if (imageFile != null)
                newsItem.ImagePath = await SaveImageAsync(imageFile);

            _context.NewsItems.Add(newsItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateNewsAsync(NewsItem newsItem, IFormFile? imageFile)
        {
            var existingNews = await _context.NewsItems.AsNoTracking().FirstOrDefaultAsync(n => n.Id == newsItem.Id);
            if (existingNews != null)
            {
                newsItem.CreatedAt = existingNews.CreatedAt;
                newsItem.Author = existingNews.Author;
                if (imageFile == null) newsItem.ImagePath = existingNews.ImagePath;
            }

            if (imageFile != null)
                newsItem.ImagePath = await SaveImageAsync(imageFile);

            _context.Update(newsItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNewsAsync(int id)
        {
            var news = await _context.NewsItems.FindAsync(id);
            if (news != null)
            {
                _context.NewsItems.Remove(news);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ToggleLikeAsync(int newsId, string userName)
        {
            var news = await _context.NewsItems.FindAsync(newsId);
            if (news == null) return false;

            if (news.LikedByUsers.Contains(userName))
                news.LikedByUsers.Remove(userName);
            else
                news.LikedByUsers.Add(userName);

            news.Likes = news.LikedByUsers.Count;
            await _context.SaveChangesAsync();
            return news.LikedByUsers.Contains(userName);
        }

        // --- ОБНОВЕНА СИСТЕМА ЗА КОМЕНТАРИ (С ОТГОВОРИ) ---
        public async Task AddCommentAsync(int newsId, string userName, string commentText, int? parentId = null)
        {
            var comment = new Comment
            {
                NewsItemId = newsId,
                Author = userName,
                Text = commentText,
                ParentCommentId = parentId,
                CreatedAt = DateTime.Now
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteCommentAsync(int commentId, string currentUser, string adminEmail)
        {
            // Вече трием по Id на коментара, а не по индекс в списъка
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment == null) return false;

            if (currentUser == comment.Author || currentUser.ToLower() == adminEmail.ToLower())
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string uploadDir = Path.Combine(_hostEnvironment.WebRootPath, "images", "news");

            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            string filePath = Path.Combine(uploadDir, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return "/images/news/" + fileName;
        }
    }
}
