using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheNewsToday.Data;
using TheNewsToday.Models;
using TheNewsToday.ViewModels; // Увери се, че това съответства на папката на модела ти

namespace TheNewsToday.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ГЛАВНИЯТ МЕТОД, КОЙТО ЗАРЕЖДА СТРАНИЦАТА
        public async Task<IActionResult> Index()
        {
            // Използваме пълния път, за да няма конфликти (CS0104)
            var model = new TheNewsToday.ViewModels.AdminDashboardViewModel
            {
                Users = await _userManager.Users.ToListAsync(),
                TotalNews = await _context.NewsItems.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            // Премахваме всички текущи роли на потребителя
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Добавяме новата роля (напр. от Guest на User)
            await _userManager.AddToRoleAsync(user, newRole);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            // Не позволяваме на админа да изтрие сам себе си
            if (user != null && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}