using Microsoft.AspNetCore.Mvc;

namespace TheNewsToday.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
