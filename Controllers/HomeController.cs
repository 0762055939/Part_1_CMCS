using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Part_1_CMCS.Models;

namespace ClaimingSystem.Controllers
{
    public class HomeController : Controller
    {
        private static List<User> Users = new List<User>
        {
            new User { Username = "lecturer1", Password = "123", Role = "Lecturer" },
            new User { Username = "coordinator1", Password = "123", Role = "Coordinator" },
            new User { Username = "manager1", Password = "123", Role = "Manager" }
        };

        private static List<Claim> Claims = new List<Claim>();

        // Welcome page
        public IActionResult Welcome() => View();

        // Register
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string username, string password, string role)
        {
            if (Users.Any(u => u.Username == username))
            {
                ViewBag.Error = "Username already exists.";
                return View();
            }

            Users.Add(new User { Username = username, Password = password, Role = role });
            ViewBag.Message = "Registration successful! Please login.";
            return RedirectToAction("Login");
        }

        // Login
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            TempData["Username"] = user.Username;
            TempData["Role"] = user.Role;
            return RedirectToAction("Dashboard");
        }

        // Dashboard
        public IActionResult Dashboard()
        {
            ViewBag.Username = TempData["Username"]?.ToString();
            ViewBag.Role = TempData["Role"]?.ToString();
            return View();
        }

        // Submit Claim
        public IActionResult SubmitClaim() => View();

        [HttpPost]
        public IActionResult SubmitClaim(string lecturer, string month, int hoursWorked, decimal hourlyRate)
        {
            var claim = new Claim
            {
                ClaimId = Claims.Count + 1,
                Lecturer = lecturer,
                Month = month,
                HoursWorked = hoursWorked,
                HourlyRate = hourlyRate
            };
            Claims.Add(claim);

            ViewBag.Message = "Claim submitted successfully!";
            return View();
        }

        // Lecturer: Track My Claims
        public IActionResult ClaimStatus()
        {
            ViewBag.Claims = Claims;
            return View();
        }

        // Coordinator/Manager: Approvals
        public IActionResult Approvals()
        {
            ViewBag.Claims = Claims;
            return View();
        }

        [HttpPost]
        public IActionResult Approve(int claimId)
        {
            var claim = Claims.FirstOrDefault(c => c.ClaimId == claimId);
            if (claim != null) claim.Status = "Approved";
            return RedirectToAction("Approvals");
        }

        [HttpPost]
        public IActionResult Reject(int claimId)
        {
            var claim = Claims.FirstOrDefault(c => c.ClaimId == claimId);
            if (claim != null) claim.Status = "Rejected";
            return RedirectToAction("Approvals");
        }

        public IActionResult Index()
        {
            return View(); // This will look for Views/Home/Index.cshtml
        }

    }
}