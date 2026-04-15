using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheNewsToday.Models;
using TheNewsToday.Services;
using Microsoft.AspNetCore.Http; // Задължително за Session/Cookies

namespace TheNewsToday.Controllers
{
    [Authorize]
    public class NewsController : Controller
    {
        private readonly NewsService _newsService;
        private const string AdminEmail = "admin@thenewstoday.com";

        public NewsController(NewsService newsService)
        {
            _newsService = newsService;
        }

        // --- СПИСЪК С НОВИНИ + ИСТОРИЯ ОТ COOKIES ---
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? category, string? searchString)
        {
            var news = await _newsService.GetAllNewsAsync(category, searchString);
            ViewData["CurrentCategory"] = category;

            // 1. Четем историята от бисквитката "RecentNews"
            string history = Request.Cookies["RecentNews"] ?? "";
            if (!string.IsNullOrEmpty(history))
            {
                var ids = history.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                 .Select(int.Parse)
                                 .ToList();

                var recentItems = new List<NewsItem>();
                foreach (var id in ids)
                {
                    var item = await _newsService.GetNewsByIdAsync(id);
                    if (item != null) recentItems.Add(item);
                }
                ViewBag.RecentNews = recentItems; // Пращаме ги към изгледа
            }

            // 2. Пример за Session: Брояч на кликове в текущата сесия
            int visits = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            visits++;
            HttpContext.Session.SetInt32("VisitCount", visits);
            ViewBag.SessionVisits = visits;

            return View(news);
        }

        // --- ДЕТАЙЛИ + ЗАПИСВАНЕ В COOKIES ---
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null) return NotFound();

            // ЛОГИКА ЗА БИСКВИТКА: Записваме, че потребителят е видял тази новина
            string history = Request.Cookies["RecentNews"] ?? "";
            var historyList = history.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

            if (!historyList.Contains(id.ToString()))
            {
                historyList.Insert(0, id.ToString()); // Слагаме най-новото ID отпред
                var limitedHistory = string.Join(",", historyList.Take(5)); // Пазим само 5

                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30), // Да се помни 1 месец
                    HttpOnly = true,
                    IsEssential = true
                };
                Response.Cookies.Append("RecentNews", limitedHistory, options);
            }

            return View(news);
        }

        // --- АДМИН ПАНЕЛ: СЪЗДАВАНЕ ---
        public IActionResult Create()
        {
            if (User.Identity?.Name?.ToLower() != AdminEmail.ToLower()) return Forbid();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsItem newsItem, IFormFile? imageFile)
        {
            if (User.Identity?.Name?.ToLower() != AdminEmail.ToLower()) return Forbid();
            ModelState.Remove("Author");
            ModelState.Remove("ImagePath");
            ModelState.Remove("LikedByUsers");
            ModelState.Remove("Comments");

            if (ModelState.IsValid)
            {
                await _newsService.CreateNewsAsync(newsItem, imageFile);
                return RedirectToAction(nameof(Index));
            }
            return View(newsItem);
        }

        // --- АДМИН ПАНЕЛ: РЕДАКТИРАНЕ ---
        public async Task<IActionResult> Edit(int id)
        {
            if (User.Identity?.Name?.ToLower() != AdminEmail.ToLower()) return Forbid();
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news == null) return NotFound();
            return View(news);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsItem newsItem, IFormFile? imageFile)
        {
            if (User.Identity?.Name?.ToLower() != AdminEmail.ToLower()) return Forbid();
            if (id != newsItem.Id) return NotFound();

            ModelState.Remove("imageFile");
            ModelState.Remove("LikedByUsers");
            ModelState.Remove("Comments");

            if (ModelState.IsValid)
            {
                await _newsService.UpdateNewsAsync(newsItem, imageFile);
                return RedirectToAction(nameof(Index));
            }
            return View(newsItem);
        }

        // --- АДМИН ПАНЕЛ: ИЗТРИВАНЕ ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (User.Identity?.Name?.ToLower() != AdminEmail.ToLower()) return Forbid();
            await _newsService.DeleteNewsAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // --- ПОТРЕБИТЕЛСКИ ДЕЙСТВИЯ: ЛАЙК И КОМЕНТАР ---
        [HttpPost]
        public async Task<IActionResult> ToggleLike(int id)
        {
            if (!User.Identity!.IsAuthenticated) return Unauthorized();
            var hasLiked = await _newsService.ToggleLikeAsync(id, User.Identity.Name!);
            var news = await _newsService.GetNewsByIdAsync(id);
            return Json(new { count = news?.LikedByUsers?.Count ?? 0, hasLiked = hasLiked });
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(int id, string comment, int? parentId = null)
        {
            if (string.IsNullOrWhiteSpace(comment)) return BadRequest();
            if (!User.Identity!.IsAuthenticated) return Unauthorized();
            await _newsService.AddCommentAsync(id, User.Identity.Name!, comment, parentId);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var success = await _newsService.DeleteCommentAsync(commentId, User.Identity!.Name!, AdminEmail);
            return success ? Ok() : Forbid();
        }
    }
}