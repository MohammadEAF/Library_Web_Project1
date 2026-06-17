using LIBRARY_Web_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LIBRARY_Web_Project.Controllers
{
    public class BorrowController : Controller
    {
        private readonly LibraryContextDb _context;

        public BorrowController(LibraryContextDb context)
        {
            _context = context;
        }

        public IActionResult BorrowBook(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return View("Login");

            // 1) CHECK: هل المستخدم استعاره مسبقاً؟
            var userBorrowed = _context.Borrows
                .FirstOrDefault(b =>
                    b.UserId == userId &&
                    b.BookId == id &&
                    !b.IsReturned);

            if (userBorrowed != null)
            {
                ViewBag.Message = "You already borrowed this book";

                return View("MyBorrows", _context.Borrows
                    .Include(b => b.Book)
                    .Where(b => b.UserId == userId && !b.IsReturned)
                    .ToList());
            }

            // 2) CHECK: هل الكتاب معار لشخص آخر؟
            var exist = _context.Borrows
                .FirstOrDefault(b => b.BookId == id && !b.IsReturned);

            if (exist != null)
            {
                ViewBag.Message = "This book is already borrowed";
                return View("BookList", _context.Books.ToList());
            }

            // 3) ADD BORROW (فقط إذا كل الشروط OK)
            _context.Borrows.Add(new Borrow
            {
                UserId = userId.Value,
                BookId = id,
                BorrowDate = DateTime.Now,
                IsReturned = false
            });

            _context.SaveChanges();

            ViewBag.Message = "Book borrowed successfully";

            return View("MyBorrows", _context.Borrows
                .Include(b => b.Book)
                .Where(b => b.UserId == userId && !b.IsReturned)
                .ToList());
        }

        public IActionResult MyBorrows()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return View("Login");

            return View(_context.Borrows
                .Include(b => b.Book)
                .Where(b => b.UserId == userId && !b.IsReturned)
                .ToList());
        }

        public IActionResult ReturnBook(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return View("Login");

            var borrow = _context.Borrows
                .FirstOrDefault(b => b.Id == id && b.UserId == userId);

            if (borrow != null)
            {
                borrow.IsReturned = true;
                _context.SaveChanges();

                ViewBag.Message = "Book returned successfully";
            }
            else
            {
                ViewBag.Message = "Borrow record not found";
            }

            return View("MyBorrows", _context.Borrows
                .Include(b => b.Book)
                .Where(b => b.UserId == userId && !b.IsReturned)
                .ToList());
        }
    }
}