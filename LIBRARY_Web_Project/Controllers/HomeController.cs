using LIBRARY_Web_Project.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LIBRARY_Web_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly LibraryContextDb _context;

        public HomeController(ILogger<HomeController> logger, LibraryContextDb context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId != null)
            {
                var user = _context.Users.FirstOrDefault(u => u.Id == userId);

                return View("~/Views/Account/Profile.cshtml", user);
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}