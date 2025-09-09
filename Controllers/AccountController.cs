using Microsoft.AspNetCore.Mvc;

namespace Part_1_CMCS.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Login page
        public IActionResult Login(string role)
        {
            ViewBag.Role = role ?? "Lecturer"; // default
            return View();
        }

        // After login (just prototype, no DB yet)
        [HttpPost]
        public IActionResult Login(string username, string password, string role)
        {
            // Just simulate login
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                TempData["Message"] = $"Welcome {username}! You are logged in as {role}.";
                return RedirectToAction("Dashboard", new { role });
            }

            ViewBag.Error = "Invalid login. Try again.";
            ViewBag.Role = role;
            return View();
        }

        // Simple dashboard per role
        public IActionResult Dashboard(string role)
        {
            ViewBag.Role = role ?? "Lecturer";
            return View();
        }
    }
}
    
