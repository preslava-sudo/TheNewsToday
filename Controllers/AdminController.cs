using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheNewsToday.Data;
using TheNewsToday.Models;

namespace TheNewsToday.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Променихме името на Index, за да съвпада с линковете по подразбиране
        public async Task<IActionResult> Index()
        {
            // СТАТИСТИКА
            ViewBag.TotalNews = await _context.NewsItems.CountAsync();
            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            ViewBag.ActiveReportsCount = await _context.UserReports.CountAsync(r => !r.IsResolved);

            // ДАННИ ЗА ТАБЛОТО
            var dashboardData = new AdminDashboardViewModel
            {
                Reports = await _context.UserReports
                    .OrderByDescending(r => r.ReportedAt)
                    .Take(5)
                    .ToListAsync(),
                Users = await _userManager.Users
                    .OrderByDescending(u => u.Id)
                    .Take(10)
                    .ToListAsync()
            };

            return View(dashboardData);
        }

        [HttpPost]
        public async Task<IActionResult> ResolveReport(int id)
        {
            var report = await _context.UserReports.FindAsync(id);
            if (report != null)
            {
                report.IsResolved = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Метод за изтриване на потребител (Админ контрол)
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null && !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }

    // Помощен модел за прехвърляне на данни към View-то
    public class AdminDashboardViewModel
    {
        public List<UserReport> Reports { get; set; } = new();
        public List<ApplicationUser> Users { get; set; } = new();
    }
}

