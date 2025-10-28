using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        // GET: /Admin/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            if (username == AdminUsername && password == AdminPassword)
            {
                HttpContext.Session.SetString("AdminLoggedIn", "true");
                TempData["Success"] = "Logged in successfully!";
                return RedirectToAction("Index", "Category");
            }

            TempData["Error"] = "Invalid username or password";
            return View();
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminLoggedIn");
            TempData["Success"] = "Logged out successfully!";
            return RedirectToAction("Login");
        }
    }
}
