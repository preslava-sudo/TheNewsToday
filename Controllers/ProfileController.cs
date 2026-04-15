using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheNewsToday.Data;
using TheNewsToday.Models;
using System.IO;

namespace TheNewsToday.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ==========================================
        // НОВИЯТ МЕТОД: PublicProfile (Оправя 404)
        // ==========================================
        public async Task<IActionResult> PublicProfile(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Home");
            }

            // Търсим потребителя по UserName, за да вземем неговия аватар и био
            var user = await _userManager.FindByNameAsync(username);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: /Profile/Index
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account", new { area = "Identity" });

            return View(user);
        }

        // GET: /Profile/Settings
        public async Task<IActionResult> Settings(string? id)
        {
            ApplicationUser? user;

            if (!string.IsNullOrEmpty(id) && User.IsInRole("Admin"))
            {
                user = await _userManager.FindByIdAsync(id);
            }
            else
            {
                user = await _userManager.GetUserAsync(User);
            }

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: /Profile/UpdateSettings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSettings(IFormFile? profilePic, string userName, string bio)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Обработка на снимката
            if (profilePic != null && profilePic.Length > 0)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(profilePic.FileName);
                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await profilePic.CopyToAsync(stream);
                }
                user.ProfilePicturePath = "/images/profiles/" + fileName;
            }

            // Обновяване на текстовите данни
            user.UserName = userName ?? user.UserName;
            user.Bio = bio ?? "";

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Settings));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View("Settings", user);
        }

        // POST: /Profile/ReportUser
        [HttpPost]
        public async Task<IActionResult> ReportUser(string reportedUserId, string reason)
        {
            var reporter = await _userManager.GetUserAsync(User);
            if (reporter == null)
                return Json(new { success = false, message = "Трябва да сте влезли в профила си." });

            var report = new UserReport
            {
                ReporterId = reporter.Id,
                ReportedUserId = reportedUserId,
                Reason = reason,
                ReportedAt = DateTime.Now,
                IsResolved = false
            };

            _context.UserReports.Add(report);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}