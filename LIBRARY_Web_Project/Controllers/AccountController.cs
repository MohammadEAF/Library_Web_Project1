using LIBRARY_Web_Project.Models;
using Microsoft.AspNetCore.Mvc;

namespace LIBRARY_Web_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly LibraryContextDb _context;

        public AccountController(LibraryContextDb context)
        {
            _context = context;
        }

        // Sign Up Page
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(User user)
        {
            var exist = _context.Users
                                       .FirstOrDefault(u => u.Email == user.Email);

            if (exist != null)
            {
                ViewBag.Message = "Email already exists";
                return View();
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);

            return View("Profile", user);
        }

        // Login Page
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var foundUser = _context.Users.FirstOrDefault(u =>
                u.Email == email &&
                u.Password == password);

            if (foundUser != null)
            {
                HttpContext.Session.SetInt32("UserId", foundUser.Id);
                HttpContext.Session.SetString("UserName", foundUser.Name);

                return View("Profile", foundUser);
            }

            ViewBag.Message = "Invalid Email or Password";
            return View();
        }

        // Profile Page
        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                ViewBag.Message = "Please Login First";
                return View("Login");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // Change Password Page
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string newPassword)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                ViewBag.Message = "Please Login First";
                return View("Login");
            }

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user != null)
            {
                user.Password = newPassword;
                _context.SaveChanges();

                ViewBag.Message = "Password changed successfully";
            }
            else
            {
                ViewBag.Message = "User not found";
            }

            return View();
        }

        // User Details
        public IActionResult Details()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return View("Login");

            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return View("~/Views/Home/Index.cshtml");
        }
    }
}